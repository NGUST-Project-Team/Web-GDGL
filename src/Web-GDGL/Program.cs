using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Web_GDGL.Data;
using Web_GDGL.Models;
using Web_GDGL.Services;

var builder = WebApplication.CreateBuilder(args);

// 時區設定 (資料庫一律存 UTC 顯示時轉換)
TimeFormat.Configure(builder.Configuration["TZ"] ?? "Asia/Taipei");

// 資料目錄路徑 (容器內預設為 /data 本機開發則回退至專案根目錄下的 data/)
var dataRoot = builder.Configuration["DATA_DIR"];
if (string.IsNullOrWhiteSpace(dataRoot))
{
    dataRoot = Directory.Exists("/data")
        ? "/data"
        : Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "..", "data"));
}
var dataPaths = new DataPaths(dataRoot);
builder.Services.AddSingleton(dataPaths);

// 持久化 DataProtection 金鑰 避免重啟容器後登入 Cookie 與 Antiforgery token 失效
if (!EF.IsDesignTime)
{
    Directory.CreateDirectory(dataPaths.Avatar);
    Directory.CreateDirectory(dataPaths.Keys);
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(dataPaths.Keys))
        .SetApplicationName("Web-GDGL");
}

// 資料庫連線字串
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    var dbHost = builder.Configuration["DB_HOST"] ?? "localhost";
    var dbPort = builder.Configuration["DB_PORT"] ?? "5432";
    var dbName = builder.Configuration["DB_NAME"];
    var dbUser = builder.Configuration["DB_USERNAME"];
    var dbPass = builder.Configuration["DB_PASSWORD"];

    if (!string.IsNullOrWhiteSpace(dbName) && !string.IsNullOrWhiteSpace(dbUser))
    {
        connectionString = $"Host={dbHost};Port={dbPort};Database={dbName};Username={dbUser};Password={dbPass}";
    }
    else if (EF.IsDesignTime)
    {
        connectionString = "Host=localhost;Port=5432;Database=web_gdgl;Username=postgres;Password=postgres";
    }
    else
    {
        throw new InvalidOperationException("找不到資料庫連線設定 請確認 DB_NAME、DB_USERNAME、DB_PASSWORD 環境變數");
    }
}

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

// ASP.NET Core Identity (密碼規則沿用預設 登入失敗 5 次封禁)
builder.Services
    .AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.User.AllowedUserNameCharacters = "";
        options.User.RequireUniqueEmail = false;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromDays(365 * 200);
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<ChineseIdentityErrorDescriber>();

// 每次請求皆驗證 SecurityStamp 確保登出、封禁、刪帳、改密碼、改權限後身份密鑰立刻失效
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.Zero;
});

// HTTP-only Cookie 身份驗證設定
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "gdgl_auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.LoginPath = "/login";
    options.SlidingExpiration = true;

    options.Events.OnValidatePrincipal = async context =>
    {
        await SecurityStampValidator.ValidatePrincipalAsync(context);
        if (context.Principal is null)
            return;

        // 額外檢查封禁狀態 即使手動修改資料庫封禁也能立即失效
        var userId = context.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return;
        }

        var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<AppUser>>();
        var user = await userManager.FindByIdAsync(userId);
        if (user is null || await userManager.IsLockedOutAsync(user))
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
        }
    };

    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }

        context.Response.Redirect("/login");
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

// 授權原則 (高權限者同樣擁有低權限)
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.User, policy => policy.RequireRole(Roles.User, Roles.Admin, Roles.Owner))
    .AddPolicy(Policies.Admin, policy => policy.RequireRole(Roles.Admin, Roles.Owner))
    .AddPolicy(Policies.Owner, policy => policy.RequireRole(Roles.Owner));

// Antiforgery (禁止跨站非 GET 請求)
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = "gdgl_csrf";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// 路由與頁面
builder.Services.Configure<RouteOptions>(options => options.LowercaseUrls = true);
builder.Services.AddControllers();
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Backend", Policies.User);
    options.Conventions.AuthorizePage("/Backend/manage", Policies.Owner);
});

// 業務邏輯 Services (DI)
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IAssignService, AssignService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAvatarService, AvatarService>();
builder.Services.AddScoped<IManageUserService, ManageUserService>();
builder.Services.AddScoped<ICalendarService, CalendarService>();
builder.Services.AddScoped<IDbInitializer, DbInitializer>();

var app = builder.Build();

if (!EF.IsDesignTime)
{
    using var scope = app.Services.CreateScope();
    var initializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
    await initializer.InitializeAsync();
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.MapControllers();

app.Run();
