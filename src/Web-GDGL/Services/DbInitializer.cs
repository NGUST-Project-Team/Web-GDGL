using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Web_GDGL.Data;
using Web_GDGL.Models;

namespace Web_GDGL.Services;

public class DbInitializer(
    AppDbContext db,
    RoleManager<IdentityRole> roleManager,
    UserManager<AppUser> userManager,
    IAvatarService avatarService,
    IConfiguration configuration,
    ILogger<DbInitializer> logger) : IDbInitializer
{
    public async Task InitializeAsync()
    {
        await db.Database.MigrateAsync();

        foreach (var roleName in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (!roleResult.Succeeded)
                {
                    var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"建立角色 {roleName} 失敗: {errors}");
                }
            }
        }

        var ownerUserName = configuration["OWNER_USERNAME"]?.Trim();
        var ownerPassword = configuration["OWNER_PASSWORD"];

        if (string.IsNullOrEmpty(ownerUserName) || string.IsNullOrEmpty(ownerPassword))
        {
            logger.LogWarning("未設定 OWNER_USERNAME 或 OWNER_PASSWORD 環境變數 略過自動建立 owner");
            return;
        }

        var existing = await userManager.FindByNameAsync(ownerUserName);
        if (existing is not null)
        {
            // 若帳號已存在 不重複建立 也不覆寫密碼、權限等級與封禁狀態
            await avatarService.EnsureDefaultRecordAsync(existing.Id);
            return;
        }

        var owner = new AppUser
        {
            UserName = ownerUserName,
            LockoutEnabled = true,
            CreatedAt = DateTime.UtcNow,
        };

        var createResult = await userManager.CreateAsync(owner, ownerPassword);
        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"建立初始 owner 失敗 (請確認 OWNER_PASSWORD 符合密碼規則): {errors}");
        }

        var addRoleResult = await userManager.AddToRoleAsync(owner, Roles.Owner);
        if (!addRoleResult.Succeeded)
        {
            var errors = string.Join("; ", addRoleResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"賦予初始 owner 權限失敗: {errors}");
        }

        await avatarService.EnsureDefaultRecordAsync(owner.Id);
        logger.LogInformation("已自動建立初始 owner 帳號: {UserName}", ownerUserName);
    }
}
