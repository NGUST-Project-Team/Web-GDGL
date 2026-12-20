using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Controllers.API;

[Route("api/v1/task")]
[Authorize(Policy = Policies.Admin)]
public class TaskController(ITaskService taskService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] long id)
    {
        var result = await taskService.GetAsync(id);
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
    {
        var result = await taskService.CreateAsync(request);
        return ToActionResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> SetComplete([FromBody] SetTaskCompleteRequest request)
    {
        var result = await taskService.SetCompleteAsync(request);
        return ToActionResult(result);
    }

    [HttpPatch]
    public async Task<IActionResult> Update([FromBody] UpdateTaskRequest request)
    {
        var result = await taskService.UpdateAsync(request);
        return ToActionResult(result);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] long id)
    {
        var result = await taskService.DeleteAsync(id);
        return ToActionResult(result);
    }
}
