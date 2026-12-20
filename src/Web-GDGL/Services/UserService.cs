using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Web_GDGL.Data;
using Web_GDGL.Models;

namespace Web_GDGL.Services;

public class UserService(
    AppDbContext db,
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : IUserService
{
    public async Task<List<UserSummary>> ListAsync()
    {
        // 分次查詢以避免 SQL JOIN
        var users = await db.Users
            .AsNoTracking()
            .OrderBy(u => u.CreatedAt)
            .ThenBy(u => u.UserName)
            .ToListAsync();

        var roles = await db.Roles.AsNoTracking().ToListAsync();
        var userRoles = await db.UserRoles.AsNoTracking().ToListAsync();

        var roleNamesById = roles.ToDictionary(r => r.Id, r => r.Name ?? Roles.User);
        var roleByUserId = new Dictionary<string, string>();
        foreach (var ur in userRoles)
        {
            if (roleNamesById.TryGetValue(ur.RoleId, out var name))
                roleByUserId[ur.UserId] = name;
        }

        var now = DateTimeOffset.UtcNow;
        return users.Select(u => new UserSummary(
            u.Id,
            u.UserName ?? "",
            roleByUserId.GetValueOrDefault(u.Id, Roles.User),
            u.LockoutEnabled && u.LockoutEnd.HasValue && u.LockoutEnd.Value > now,
            u.CreatedAt)).ToList();
    }

    public async Task<UserSummary?> GetSummaryAsync(string userId)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            return null;

        var userRole = await db.UserRoles.AsNoTracking().FirstOrDefaultAsync(ur => ur.UserId == userId);
        var roleName = Roles.User;
        if (userRole is not null)
        {
            var role = await db.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Id == userRole.RoleId);
            if (role?.Name is not null)
                roleName = role.Name;
        }

        var now = DateTimeOffset.UtcNow;
        return new UserSummary(
            user.Id,
            user.UserName ?? "",
            roleName,
            user.LockoutEnabled && user.LockoutEnd.HasValue && user.LockoutEnd.Value > now,
            user.CreatedAt);
    }

    public async Task<ServiceResult> ChangeNameAsync(string userId, ChangeNameRequest request)
    {
        var newName = request.UserName.Trim();
        if (string.IsNullOrEmpty(newName))
            return ServiceResult.BadRequest("請輸入名稱");

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return ServiceResult.NotFound("找不到使用者");

        if (string.Equals(user.UserName, newName, StringComparison.Ordinal))
            return ServiceResult.Ok();

        var existing = await userManager.FindByNameAsync(newName);
        if (existing is not null && existing.Id != user.Id)
            return ServiceResult.Conflict($"名稱「{newName}」已被使用");

        var result = await userManager.SetUserNameAsync(user, newName);
        if (!result.Succeeded)
            return ServiceResult.FromIdentity(result);

        await signInManager.RefreshSignInAsync(user);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> ChangePasswordAsync(string userId, ChangePasswordRequest request)
    {
        if (request.ConfirmPassword is not null && request.ConfirmPassword != request.NewPassword)
            return ServiceResult.BadRequest("兩次輸入的新密碼不一致");

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return ServiceResult.NotFound("找不到使用者");

        var result = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
            return ServiceResult.FromIdentity(result);

        // 修改密碼後立即使已發出的身份密鑰失效 並登出要求重新登入
        await userManager.UpdateSecurityStampAsync(user);
        await signInManager.SignOutAsync();
        return ServiceResult.Ok();
    }
}
