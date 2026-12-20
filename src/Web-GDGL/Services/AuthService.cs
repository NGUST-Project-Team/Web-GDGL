using Microsoft.AspNetCore.Identity;
using Web_GDGL.Models;

namespace Web_GDGL.Services;

public class AuthService(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : IAuthService
{
    /// <summary>無期限封禁使用之到期時間</summary>
    public static readonly DateTimeOffset PermanentLockoutEnd = new(9999, 12, 31, 23, 59, 59, TimeSpan.Zero);

    public async Task<ServiceResult> LoginAsync(LoginRequest request)
    {
        var userName = request.UserName.Trim();
        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(request.Password))
            return ServiceResult.Unauthorized("名稱或密碼錯誤");

        var user = await userManager.FindByNameAsync(userName);
        if (user is null)
            return ServiceResult.Unauthorized("名稱或密碼錯誤");

        if (await userManager.IsLockedOutAsync(user))
            return ServiceResult.Unauthorized("此帳號已被封禁 請聯絡管理員");

        var result = await signInManager.PasswordSignInAsync(
            user,
            request.Password,
            isPersistent: false,
            lockoutOnFailure: true);

        if (result.Succeeded)
            return ServiceResult.Ok();

        if (result.IsLockedOut)
        {
            await userManager.SetLockoutEndDateAsync(user, PermanentLockoutEnd);
            await userManager.UpdateSecurityStampAsync(user);
            return ServiceResult.Unauthorized("連續登入失敗過多 此帳號已被無期限封禁");
        }

        return ServiceResult.Unauthorized("名稱或密碼錯誤");
    }

    public async Task<ServiceResult> LogoutAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is not null)
            await userManager.UpdateSecurityStampAsync(user);

        await signInManager.SignOutAsync();
        return ServiceResult.Ok();
    }
}
