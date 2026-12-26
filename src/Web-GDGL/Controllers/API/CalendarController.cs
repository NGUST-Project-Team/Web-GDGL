using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Controllers.API;

[Route("api/v1/calendar")]
[Authorize(Policy = Policies.User)]
public class CalendarController(ICalendarService calendarService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int? year, [FromQuery] int? month)
    {
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeFormat.Zone));
        var targetYear = year is >= 1970 and <= 2100 ? year.Value : today.Year;
        var targetMonth = month is >= 1 and <= 12 ? month.Value : today.Month;

        var start = new DateOnly(targetYear, targetMonth, 1);
        var end = start.AddMonths(1).AddDays(-1);
        var events = await calendarService.ListByRangeAsync(start, end);
        return Ok(events);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCalendarEventRequest request)
    {
        var result = await calendarService.CreateAsync(request);
        return ToActionResult(result);
    }

    [HttpPatch]
    public async Task<IActionResult> Update([FromBody] UpdateCalendarEventRequest request)
    {
        var result = await calendarService.UpdateAsync(request);
        return ToActionResult(result);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] long id)
    {
        var result = await calendarService.DeleteAsync(id);
        return ToActionResult(result);
    }
}
