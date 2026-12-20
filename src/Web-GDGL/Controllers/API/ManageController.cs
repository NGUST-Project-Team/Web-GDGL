using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Controllers.API;

[Route("api/v1/manage")]
[Authorize(Policy = Policies.Owner)]
public class ManageController(IManageUserService manageUserService) : ApiControllerBase
{
    [HttpPost("user")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        var result = await manageUserService.CreateUserAsync(request);
        return ToActionResult(result);
    }

    [HttpDelete("user")]
    public async Task<IActionResult> DeleteUser([FromQuery] string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return BadRequest(new { message = "請指定使用者" });

        var result = await manageUserService.DeleteUserAsync(id);
        return ToActionResult(result);
    }

    [HttpPost("user/password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var result = await manageUserService.ResetPasswordAsync(request);
        return ToActionResult(result);
    }

    [HttpPost("user/role")]
    public async Task<IActionResult> SetRole([FromBody] SetRoleRequest request)
    {
        var result = await manageUserService.SetRoleAsync(request);
        return ToActionResult(result);
    }

    [HttpPost("user/lock")]
    public async Task<IActionResult> SetLock([FromBody] SetLockRequest request)
    {
        var result = await manageUserService.SetLockAsync(request);
        return ToActionResult(result);
    }
}
