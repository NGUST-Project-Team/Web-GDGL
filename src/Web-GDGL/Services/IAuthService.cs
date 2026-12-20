using Web_GDGL.Models;

namespace Web_GDGL.Services;

public interface IAuthService
{
    Task<ServiceResult> LoginAsync(LoginRequest request);
    Task<ServiceResult> LogoutAsync(string userId);
}
