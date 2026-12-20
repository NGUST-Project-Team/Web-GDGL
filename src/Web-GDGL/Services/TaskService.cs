using Microsoft.EntityFrameworkCore;
using Web_GDGL.Data;
using Web_GDGL.Models;

namespace Web_GDGL.Services;

public class TaskService(AppDbContext db) : ITaskService
{
    public Task<List<TaskItem>> ListAsync()
    {
        return db.Tasks
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task<ServiceResult<TaskItem>> GetAsync(long id)
    {
        var task = await db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        return task is null
            ? ServiceResult<TaskItem>.Fail(ServiceResult.NotFound("找不到指定的任務"))
            : ServiceResult<TaskItem>.Ok(task);
    }

    public async Task<ServiceResult<TaskItem>> CreateAsync(CreateTaskRequest request)
    {
        var title = request.Title.Trim();
        if (string.IsNullOrEmpty(title))
            return ServiceResult<TaskItem>.Fail(ServiceResult.BadRequest("請輸入任務標題"));

        if (title.Length > 200)
            return ServiceResult<TaskItem>.Fail(ServiceResult.BadRequest("標題不可超過 200 字"));

        var task = new TaskItem
        {
            Title = title,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Complete = false,
            CreatedAt = DateTime.UtcNow,
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        return ServiceResult<TaskItem>.Ok(task);
    }

    public async Task<ServiceResult<TaskItem>> SetCompleteAsync(SetTaskCompleteRequest request)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == request.Id);
        if (task is null)
            return ServiceResult<TaskItem>.Fail(ServiceResult.NotFound("找不到指定的任務"));

        task.Complete = request.Complete;
        await db.SaveChangesAsync();
        return ServiceResult<TaskItem>.Ok(task);
    }

    public async Task<ServiceResult<TaskItem>> UpdateAsync(UpdateTaskRequest request)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == request.Id);
        if (task is null)
            return ServiceResult<TaskItem>.Fail(ServiceResult.NotFound("找不到指定的任務"));

        if (request.Title is not null)
        {
            var title = request.Title.Trim();
            if (string.IsNullOrEmpty(title))
                return ServiceResult<TaskItem>.Fail(ServiceResult.BadRequest("標題不可為空"));
            if (title.Length > 200)
                return ServiceResult<TaskItem>.Fail(ServiceResult.BadRequest("標題不可超過 200 字"));
            task.Title = title;
        }

        if (request.Description is not null)
            task.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

        await db.SaveChangesAsync();
        return ServiceResult<TaskItem>.Ok(task);
    }

    public async Task<ServiceResult> DeleteAsync(long id)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task is null)
            return ServiceResult.NotFound("找不到指定的任務");

        db.Tasks.Remove(task);
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
