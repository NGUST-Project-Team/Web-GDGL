using Microsoft.EntityFrameworkCore;
using Web_GDGL.Data;
using Web_GDGL.Models;

namespace Web_GDGL.Services;

public class AssignService(AppDbContext db) : IAssignService
{
    public async Task<ServiceResult<List<UserSummary>>> GetAssigneesAsync(long taskId)
    {
        var taskExists = await db.Tasks.AsNoTracking().AnyAsync(t => t.Id == taskId);
        if (!taskExists)
            return ServiceResult<List<UserSummary>>.Fail(ServiceResult.NotFound("找不到指定的任務"));

        // 分次查詢以避免 SQL JOIN
        var assignments = await db.Assignments
            .AsNoTracking()
            .Where(a => a.TaskId == taskId)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync();

        if (assignments.Count == 0)
            return ServiceResult<List<UserSummary>>.Ok([]);

        var userIds = assignments.Select(a => a.UserId).ToList();
        var users = await db.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToListAsync();

        var userRoles = await db.UserRoles
            .AsNoTracking()
            .Where(ur => userIds.Contains(ur.UserId))
            .ToListAsync();

        var roles = await db.Roles.AsNoTracking().ToListAsync();
        var roleNamesById = roles.ToDictionary(r => r.Id, r => r.Name ?? Roles.User);
        var roleByUserId = new Dictionary<string, string>();
        foreach (var ur in userRoles)
        {
            if (roleNamesById.TryGetValue(ur.RoleId, out var name))
                roleByUserId[ur.UserId] = name;
        }

        var userMap = users.ToDictionary(u => u.Id);
        var now = DateTimeOffset.UtcNow;
        var list = new List<UserSummary>();
        foreach (var a in assignments)
        {
            if (!userMap.TryGetValue(a.UserId, out var u))
                continue;

            list.Add(new UserSummary(
                u.Id,
                u.UserName ?? "",
                roleByUserId.GetValueOrDefault(u.Id, Roles.User),
                u.LockoutEnabled && u.LockoutEnd.HasValue && u.LockoutEnd.Value > now,
                u.CreatedAt));
        }

        return ServiceResult<List<UserSummary>>.Ok(list);
    }

    public async Task<TaskAssignmentSummary> GetAssignmentSummaryAsync(string currentUserId)
    {
        // 單表查詢以避免 SQL JOIN
        var rows = await db.Assignments
            .AsNoTracking()
            .Select(a => new { a.TaskId, a.UserId })
            .ToListAsync();

        var assignedTaskIds = new HashSet<long>();
        var myAssignedTaskIds = new HashSet<long>();
        foreach (var row in rows)
        {
            assignedTaskIds.Add(row.TaskId);
            if (row.UserId == currentUserId)
                myAssignedTaskIds.Add(row.TaskId);
        }

        return new TaskAssignmentSummary(assignedTaskIds, myAssignedTaskIds);
    }

    public Task<bool> IsAssignedAsync(long taskId, string userId)
    {
        return db.Assignments.AsNoTracking().AnyAsync(a => a.TaskId == taskId && a.UserId == userId);
    }

    public async Task<ServiceResult> AssignAsync(AssignRequest request)
    {
        var taskExists = await db.Tasks.AsNoTracking().AnyAsync(t => t.Id == request.TaskId);
        if (!taskExists)
            return ServiceResult.NotFound("找不到指定的任務");

        var userExists = await db.Users.AsNoTracking().AnyAsync(u => u.Id == request.UserId);
        if (!userExists)
            return ServiceResult.NotFound("找不到指定的使用者");

        var exists = await db.Assignments
            .AsNoTracking()
            .AnyAsync(a => a.TaskId == request.TaskId && a.UserId == request.UserId);
        if (exists)
            return ServiceResult.Conflict("該使用者已被指派此任務");

        db.Assignments.Add(new TaskAssignment
        {
            TaskId = request.TaskId,
            UserId = request.UserId,
            CreatedAt = DateTime.UtcNow,
        });
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UnassignAsync(long taskId, string userId)
    {
        var assignment = await db.Assignments
            .FirstOrDefaultAsync(a => a.TaskId == taskId && a.UserId == userId);
        if (assignment is null)
            return ServiceResult.NotFound("找不到該指派紀錄");

        db.Assignments.Remove(assignment);
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
