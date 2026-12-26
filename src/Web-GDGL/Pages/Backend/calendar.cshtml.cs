using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Pages.Backend;

[Authorize(Policy = Policies.User)]
public class CalendarModel(ICalendarService calendarService) : PageModel
{
    public record CalendarDayCell(DateOnly Date, bool IsCurrentMonth, bool IsToday, List<CalendarEvent> Events);

    public int Year { get; private set; }
    public int Month { get; private set; }
    public DateOnly PrevMonth { get; private set; }
    public DateOnly NextMonth { get; private set; }
    public string DefaultDateInput { get; private set; } = "";
    public List<CalendarDayCell> Days { get; private set; } = [];

    public async Task OnGetAsync([FromQuery] int? year, [FromQuery] int? month)
    {
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeFormat.Zone));
        Year = year is >= 1970 and <= 2100 ? year.Value : today.Year;
        Month = month is >= 1 and <= 12 ? month.Value : today.Month;

        var firstOfMonth = new DateOnly(Year, Month, 1);
        var lastOfMonth = firstOfMonth.AddMonths(1).AddDays(-1);
        PrevMonth = firstOfMonth.AddMonths(-1);
        NextMonth = firstOfMonth.AddMonths(1);

        var defaultDate = (Year == today.Year && Month == today.Month) ? today : firstOfMonth;
        DefaultDateInput = defaultDate.ToString("yyyy-MM-dd");

        // 由週日開始到週六結束的完整月曆格線
        var gridStart = firstOfMonth.AddDays(-(int)firstOfMonth.DayOfWeek);
        var gridEnd = lastOfMonth.AddDays(6 - (int)lastOfMonth.DayOfWeek);

        var events = await calendarService.ListByRangeAsync(gridStart, gridEnd);
        var eventsByDate = events
            .GroupBy(e => e.EventDate)
            .ToDictionary(g => g.Key, g => g.ToList());

        var cells = new List<CalendarDayCell>();
        for (var d = gridStart; d <= gridEnd; d = d.AddDays(1))
        {
            cells.Add(new CalendarDayCell(
                d,
                d.Month == Month && d.Year == Year,
                d == today,
                eventsByDate.GetValueOrDefault(d, [])));
        }

        Days = cells;
    }
}
