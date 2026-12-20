using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Pages.Backend;

[Authorize(Policy = Policies.User)]
public class TaskDetailModel(
    ITaskService taskService,
    IAssignService assignService,
    IReportService reportService,
    IUserService userService) : PageModel
{
    public TaskItem TaskItem { get; private set; } = new();
    public List<UserSummary> Assignees { get; private set; } = [];
    public List<UserSummary> AvailableUsers { get; private set; } = [];
    public List<ReportView> Reports { get; private set; } = [];
    public bool CanManageTasks { get; private set; }
    public bool IsCurrentUserAssigned { get; private set; }

    public async Task<IActionResult> OnGetAsync([FromQuery] long? id)
    {
        if (id is null || id <= 0)
            return NotFound();

        var taskResult = await taskService.GetAsync(id.Value);
        if (!taskResult.Succeeded || taskResult.Data is null)
            return NotFound();

        TaskItem = taskResult.Data;
        CanManageTasks = User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Owner);

        var assigneesResult = await assignService.GetAssigneesAsync(TaskItem.Id);
        Assignees = assigneesResult.Data ?? [];

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        IsCurrentUserAssigned = Assignees.Any(a => a.Id == currentUserId);

        if (CanManageTasks)
        {
            var allUsers = await userService.ListAsync();
            var assignedIds = Assignees.Select(a => a.Id).ToHashSet();
            AvailableUsers = allUsers.Where(u => !assignedIds.Contains(u.Id)).ToList();
        }

        var reportsResult = await reportService.GetByTaskAsync(TaskItem.Id);
        Reports = reportsResult.Data ?? [];

        return Page();
    }
}
