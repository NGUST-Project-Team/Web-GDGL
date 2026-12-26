using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Pages.Backend;

[Authorize(Policy = Policies.User)]
public class TaskListModel(ITaskService taskService, IAssignService assignService) : PageModel
{
    public List<TaskItem> MyTasks { get; private set; } = [];
    public List<TaskItem> OpenTasks { get; private set; } = [];
    public List<TaskItem> AssignedTasks { get; private set; } = [];
    public List<TaskItem> UnassignedTasks { get; private set; } = [];
    public List<TaskItem> ClosedTasks { get; private set; } = [];
    public bool CanManageTasks { get; private set; }

    public async Task OnGetAsync()
    {
        CanManageTasks = User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Owner);
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        // 分次查詢以避免 SQL JOIN
        var allTasks = await taskService.ListAsync();
        var assignmentSummary = await assignService.GetAssignmentSummaryAsync(currentUserId);

        OpenTasks = allTasks.Where(t => !t.Complete).ToList();
        ClosedTasks = allTasks.Where(t => t.Complete).ToList();
        MyTasks = OpenTasks.Where(t => assignmentSummary.MyAssignedTaskIds.Contains(t.Id)).ToList();
        AssignedTasks = OpenTasks.Where(t => assignmentSummary.AssignedTaskIds.Contains(t.Id)).ToList();
        UnassignedTasks = OpenTasks.Where(t => !assignmentSummary.AssignedTaskIds.Contains(t.Id)).ToList();
    }
}
