using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Web_GDGL.Data;
using Web_GDGL.Models;

namespace Web_GDGL.Services;

public class ManageUserService(
    AppDbContext db,
    UserManager<AppUser> userManager,
    IAvatarService avatarService) : IManageUserService
{
    public async Task<ServiceResult<UserSummary>> CreateUserAsync(CreateUserRequest request)
    {
        var userName = request.UserName.Trim();
        if (string.IsNullOrEmpty(userName))
            return ServiceResult<UserSummary>.Fail(ServiceResult.BadRequest("請輸入名稱"));

        if (!Roles.IsValid(request.Role))
            return ServiceResult<UserSummary>.Fail(ServiceResult.BadRequest("無效的權限等級"));

        var existing = await userManager.FindByNameAsync(userName);
        if (existing is not null)
            return ServiceResult<UserSummary>.Fail(ServiceResult.Conflict($"名稱「{userName}」已被使用"));

        var user = new AppUser
        {
            UserName = userName,
            LockoutEnabled = true,
            CreatedAt = DateTime.UtcNow,
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
            return ServiceResult<UserSummary>.Fail(ServiceResult.FromIdentity(createResult));

        var roleResult = await userManager.AddToRoleAsync(user, request.Role);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            return ServiceResult<UserSummary>.Fail(ServiceResult.FromIdentity(roleResult));
        }

        await avatarService.EnsureDefaultRecordAsync(user.Id);

        return ServiceResult<UserSummary>.Ok(new UserSummary(
            user.Id,
            user.UserName ?? "",
            request.Role,
            false,
            user.CreatedAt));
    }

    public async Task<ServiceResult> DeleteUserAsync(string targetUserId)
    {
        var user = await userManager.FindByIdAsync(targetUserId);
        if (user is null)
            return ServiceResult.NotFound("找不到指定的使用者");

        if (await IsLastOwnerAsync(user.Id))
            return ServiceResult.BadRequest("不可刪除最後一個 owner");

        // 先記下頭像並移除磁碟上的自訂頭像檔案 (default.jpeg 不會被刪除)
        await avatarService.DeleteCustomFileOnDiskAsync(user.Id);

        var result = await userManager.DeleteAsync(user);
        return ServiceResult.FromIdentity(result);
    }

    public async Task<ServiceResult> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await userManager.FindByIdAsync(request.Id);
        if (user is null)
            return ServiceResult.NotFound("找不到指定的使用者");

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, request.NewPassword);
        if (!result.Succeeded)
            return ServiceResult.FromIdentity(result);

        await userManager.UpdateSecurityStampAsync(user);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> SetRoleAsync(SetRoleRequest request)
    {
        if (!Roles.IsValid(request.Role))
            return ServiceResult.BadRequest("無效的權限等級");

        var user = await userManager.FindByIdAsync(request.Id);
        if (user is null)
            return ServiceResult.NotFound("找不到指定的使用者");

        var currentRoles = await GetUserRoleNamesAsync(user.Id);
        if (currentRoles.Count == 1 && currentRoles[0] == request.Role)
            return ServiceResult.Ok();

        if (currentRoles.Contains(Roles.Owner) && request.Role != Roles.Owner && await IsLastOwnerAsync(user.Id))
            return ServiceResult.BadRequest("不可將最後一個 owner 降級");

        if (currentRoles.Count > 0)
        {
            var removeResult = await userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
                return ServiceResult.FromIdentity(removeResult);
        }

        var addResult = await userManager.AddToRoleAsync(user, request.Role);
        if (!addResult.Succeeded)
            return ServiceResult.FromIdentity(addResult);

        // 修改權限等級後立即使已發出的身份密鑰失效
        await userManager.UpdateSecurityStampAsync(user);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> SetLockAsync(SetLockRequest request)
    {
        var user = await userManager.FindByIdAsync(request.Id);
        if (user is null)
            return ServiceResult.NotFound("找不到指定的使用者");

        if (request.Locked)
        {
            await userManager.SetLockoutEnabledAsync(user, true);
            var lockResult = await userManager.SetLockoutEndDateAsync(user, AuthService.PermanentLockoutEnd);
            if (!lockResult.Succeeded)
                return ServiceResult.FromIdentity(lockResult);

            // 封禁後立即使已發出的身份密鑰失效
            await userManager.UpdateSecurityStampAsync(user);
        }
        else
        {
            var unlockResult = await userManager.SetLockoutEndDateAsync(user, null);
            if (!unlockResult.Succeeded)
                return ServiceResult.FromIdentity(unlockResult);

            await userManager.ResetAccessFailedCountAsync(user);
        }

        return ServiceResult.Ok();
    }

    private async Task<bool> IsLastOwnerAsync(string userId)
    {
        // 分次查詢以避免 SQL JOIN
        var ownerRole = await db.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Name == Roles.Owner);
        if (ownerRole is null)
            return false;

        var ownerUserIds = await db.UserRoles
            .AsNoTracking()
            .Where(ur => ur.RoleId == ownerRole.Id)
            .Select(ur => ur.UserId)
            .ToListAsync();

        return ownerUserIds.Contains(userId) && ownerUserIds.Count <= 1;
    }

    private async Task<List<string>> GetUserRoleNamesAsync(string userId)
    {
        // 分次查詢以避免 SQL JOIN
        var roleIds = await db.UserRoles
            .AsNoTracking()
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.RoleId)
            .ToListAsync();

        if (roleIds.Count == 0)
            return [];

        return await db.Roles
            .AsNoTracking()
            .Where(r => roleIds.Contains(r.Id) && r.Name != null)
            .Select(r => r.Name!)
            .ToListAsync();
    }
}
