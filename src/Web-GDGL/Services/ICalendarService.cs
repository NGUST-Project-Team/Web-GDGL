using Web_GDGL.Models;

namespace Web_GDGL.Services;

public interface ICalendarService
{
    Task<List<CalendarEvent>> ListByRangeAsync(DateOnly start, DateOnly end);
    Task<ServiceResult<CalendarEvent>> CreateAsync(CreateCalendarEventRequest request);
    Task<ServiceResult<CalendarEvent>> UpdateAsync(UpdateCalendarEventRequest request);
    Task<ServiceResult> DeleteAsync(long id);
}
