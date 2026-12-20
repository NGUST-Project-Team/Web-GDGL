using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Pages.Backend;

[Authorize(Policy = Policies.Owner)]
public class ManageModel(IUserService userService) : PageModel
{
    public List<UserSummary> Users { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Users = await userService.ListAsync();
    }
}
