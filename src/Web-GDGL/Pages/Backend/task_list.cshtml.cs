using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Pages.Backend;

[Authorize(Policy = Policies.User)]
public class TaskListModel(ITaskService taskService) : PageModel
{
    public List<TaskItem> OpenTasks { get; private set; } = [];
    public List<TaskItem> ClosedTasks { get; private set; } = [];
    public bool CanManageTasks { get; private set; }

    public async Task OnGetAsync()
    {
        CanManageTasks = User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Owner);
        var allTasks = await taskService.ListAsync();
        OpenTasks = allTasks.Where(t => !t.Complete).ToList();
        ClosedTasks = allTasks.Where(t => t.Complete).ToList();
    }
}
