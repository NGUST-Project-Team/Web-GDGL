using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Controllers.API;

[Route("api/v1/reports")]
[Authorize(Policy = Policies.User)]
public class ReportsController(IReportService reportService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] long taskId)
    {
        var result = await reportService.GetByTaskAsync(taskId);
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReportRequest request)
    {
        var result = await reportService.CreateAsync(CurrentUserId, request);
        return ToActionResult(result);
    }
}
