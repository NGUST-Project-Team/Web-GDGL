using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Controllers.API;

[Route("api/v1")]
public class AuthController(IAuthService authService) : ApiControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await authService.LoginAsync(request);
        return ToActionResult(result);
    }

    [HttpPost("logout")]
    [Authorize(Policy = Policies.User)]
    public async Task<IActionResult> Logout()
    {
        var result = await authService.LogoutAsync(CurrentUserId);
        return ToActionResult(result);
    }
}
