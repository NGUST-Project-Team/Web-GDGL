using Microsoft.EntityFrameworkCore;
using Web_GDGL.Data;
using Web_GDGL.Models;

namespace Web_GDGL.Services;

public class ReportService(AppDbContext db) : IReportService
{
    public async Task<ServiceResult<List<ReportView>>> GetByTaskAsync(long taskId)
    {
        var taskExists = await db.Tasks.AsNoTracking().AnyAsync(t => t.Id == taskId);
        if (!taskExists)
            return ServiceResult<List<ReportView>>.Fail(ServiceResult.NotFound("找不到指定的任務"));

        // 分次查詢以避免 SQL JOIN
        var reports = await db.Reports
            .AsNoTracking()
            .Where(r => r.TaskId == taskId)
            .OrderBy(r => r.CreatedAt)
            .ThenBy(r => r.Id)
            .ToListAsync();

        if (reports.Count == 0)
            return ServiceResult<List<ReportView>>.Ok([]);

        var userIds = reports.Select(r => r.UserId).Distinct().ToList();
        var users = await db.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToListAsync();
        var nameById = users.ToDictionary(u => u.Id, u => u.UserName ?? "");

        var list = reports.Select(r => new ReportView(
            r.Id,
            r.TaskId,
            r.UserId,
            nameById.GetValueOrDefault(r.UserId, "(已刪除使用者)"),
            r.Content,
            r.CreatedAt)).ToList();

        return ServiceResult<List<ReportView>>.Ok(list);
    }

    public async Task<ServiceResult<ReportView>> CreateAsync(string userId, CreateReportRequest request)
    {
        var content = request.Content.Trim();
        if (string.IsNullOrEmpty(content))
            return ServiceResult<ReportView>.Fail(ServiceResult.BadRequest("請輸入回報內容"));

        var task = await db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == request.TaskId);
        if (task is null)
            return ServiceResult<ReportView>.Fail(ServiceResult.NotFound("找不到指定的任務"));

        if (task.Complete)
            return ServiceResult<ReportView>.Fail(ServiceResult.BadRequest("已關閉的任務不可新增回報"));

        var isAssigned = await db.Assignments
            .AsNoTracking()
            .AnyAsync(a => a.TaskId == request.TaskId && a.UserId == userId);
        if (!isAssigned)
            return ServiceResult<ReportView>.Fail(ServiceResult.Forbidden("只能為被指派到自己的任務撰寫回報"));

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            return ServiceResult<ReportView>.Fail(ServiceResult.NotFound("找不到使用者"));

        var report = new Report
        {
            TaskId = request.TaskId,
            UserId = userId,
            Content = content,
            CreatedAt = DateTime.UtcNow,
        };

        db.Reports.Add(report);
        await db.SaveChangesAsync();

        var view = new ReportView(
            report.Id,
            report.TaskId,
            report.UserId,
            user.UserName ?? "",
            report.Content,
            report.CreatedAt);

        return ServiceResult<ReportView>.Ok(view);
    }
}
