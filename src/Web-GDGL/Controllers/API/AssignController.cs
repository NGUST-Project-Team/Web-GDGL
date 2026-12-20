using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Controllers.API;

[Route("api/v1/assign")]
[Authorize(Policy = Policies.Admin)]
public class AssignController(IAssignService assignService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] long taskId)
    {
        var result = await assignService.GetAssigneesAsync(taskId);
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AssignRequest request)
    {
        var result = await assignService.AssignAsync(request);
        return ToActionResult(result);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] long taskId, [FromQuery] string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return BadRequest(new { message = "請指定使用者" });

        var result = await assignService.UnassignAsync(taskId, userId);
        return ToActionResult(result);
    }
}
