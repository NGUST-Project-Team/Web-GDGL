using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Controllers.API;

[Route("api/v1/user")]
[Authorize(Policy = Policies.User)]
public class UserController(IUserService userService, IAvatarService avatarService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var users = await userService.ListAsync();
        return Ok(users);
    }

    [HttpPost("name")]
    public async Task<IActionResult> ChangeName([FromBody] ChangeNameRequest request)
    {
        var result = await userService.ChangeNameAsync(CurrentUserId, request);
        return ToActionResult(result);
    }

    [HttpPost("password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var result = await userService.ChangePasswordAsync(CurrentUserId, request);
        return ToActionResult(result);
    }

    [HttpGet("avatar")]
    public async Task<IActionResult> GetAvatar([FromQuery] string? userId)
    {
        var targetId = string.IsNullOrWhiteSpace(userId) ? CurrentUserId : userId;
        var result = await avatarService.GetFileAsync(targetId);
        if (!result.Succeeded || result.Data is null)
            return ToActionResult(result);

        Response.Headers.CacheControl = "no-cache";
        return PhysicalFile(result.Data.FullPath, result.Data.ContentType);
    }

    [HttpPost("avatar")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> UploadAvatar(IFormFile file)
    {
        var result = await avatarService.UploadAsync(CurrentUserId, file);
        return ToActionResult(result);
    }

    [HttpDelete("avatar")]
    public async Task<IActionResult> DeleteAvatar()
    {
        var result = await avatarService.DeleteAsync(CurrentUserId);
        return ToActionResult(result);
    }
}
