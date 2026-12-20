using Web_GDGL.Models;

namespace Web_GDGL.Services;

public interface IManageUserService
{
    Task<ServiceResult<UserSummary>> CreateUserAsync(CreateUserRequest request);
    Task<ServiceResult> DeleteUserAsync(string targetUserId);
    Task<ServiceResult> ResetPasswordAsync(ResetPasswordRequest request);
    Task<ServiceResult> SetRoleAsync(SetRoleRequest request);
    Task<ServiceResult> SetLockAsync(SetLockRequest request);
}
