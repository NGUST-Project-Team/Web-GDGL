using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Web_GDGL.Data;
using Web_GDGL.Models;

namespace Web_GDGL.Services;

public class CalendarService(AppDbContext db) : ICalendarService
{
    public Task<List<CalendarEvent>> ListByRangeAsync(DateOnly start, DateOnly end)
    {
        return db.CalendarEvents
            .AsNoTracking()
            .Where(e => e.EventDate >= start && e.EventDate <= end)
            .OrderBy(e => e.EventDate)
            .ThenBy(e => e.CreatedAt)
            .ThenBy(e => e.Id)
            .ToListAsync();
    }

    public async Task<ServiceResult<CalendarEvent>> CreateAsync(CreateCalendarEventRequest request)
    {
        var validation = ValidateEventInput(request.EventDate, request.Title, request.Description);
        if (!validation.Succeeded)
            return ServiceResult<CalendarEvent>.Fail(validation);

        var (eventDate, title, description) = validation.Data;
        var item = new CalendarEvent
        {
            EventDate = eventDate,
            Title = title,
            Description = description,
            CreatedAt = DateTime.UtcNow,
        };

        db.CalendarEvents.Add(item);
        await db.SaveChangesAsync();
        return ServiceResult<CalendarEvent>.Ok(item);
    }

    public async Task<ServiceResult<CalendarEvent>> UpdateAsync(UpdateCalendarEventRequest request)
    {
        var item = await db.CalendarEvents.FirstOrDefaultAsync(e => e.Id == request.Id);
        if (item is null)
            return ServiceResult<CalendarEvent>.Fail(ServiceResult.NotFound("找不到指定的行程"));

        var validation = ValidateEventInput(request.EventDate, request.Title, request.Description);
        if (!validation.Succeeded)
            return ServiceResult<CalendarEvent>.Fail(validation);

        var (eventDate, title, description) = validation.Data;
        item.EventDate = eventDate;
        item.Title = title;
        item.Description = description;

        await db.SaveChangesAsync();
        return ServiceResult<CalendarEvent>.Ok(item);
    }

    public async Task<ServiceResult> DeleteAsync(long id)
    {
        var item = await db.CalendarEvents.FirstOrDefaultAsync(e => e.Id == id);
        if (item is null)
            return ServiceResult.NotFound("找不到指定的行程");

        db.CalendarEvents.Remove(item);
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    private static ServiceResult<(DateOnly EventDate, string Title, string? Description)> ValidateEventInput(
        string? rawDate,
        string? rawTitle,
        string? rawDescription)
    {
        if (!DateOnly.TryParseExact(
                rawDate?.Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var eventDate))
        {
            return ServiceResult<(DateOnly, string, string?)>.Fail(
                ServiceResult.BadRequest("日期格式不正確 請使用 yyyy-MM-dd"));
        }

        var title = rawTitle?.Trim() ?? "";
        if (string.IsNullOrEmpty(title))
            return ServiceResult<(DateOnly, string, string?)>.Fail(ServiceResult.BadRequest("請輸入行程標題"));

        if (title.Length > 200)
            return ServiceResult<(DateOnly, string, string?)>.Fail(ServiceResult.BadRequest("行程標題不可超過 200 字"));

        var description = string.IsNullOrWhiteSpace(rawDescription) ? null : rawDescription.Trim();
        if (description is not null && description.Length > 2000)
            return ServiceResult<(DateOnly, string, string?)>.Fail(ServiceResult.BadRequest("行程說明不可超過 2000 字"));

        return ServiceResult<(DateOnly, string, string?)>.Ok((eventDate, title, description));
    }
}
