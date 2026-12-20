using Web_GDGL.Models;

namespace Web_GDGL.Services;

public interface IUserService
{
    Task<List<UserSummary>> ListAsync();
    Task<UserSummary?> GetSummaryAsync(string userId);
    Task<ServiceResult> ChangeNameAsync(string userId, ChangeNameRequest request);
    Task<ServiceResult> ChangePasswordAsync(string userId, ChangePasswordRequest request);
}
