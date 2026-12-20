using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_GDGL.Models;
using Web_GDGL.Services;

namespace Web_GDGL.Pages.Backend;

[Authorize(Policy = Policies.User)]
public class SettingModel(IUserService userService) : PageModel
{
    public UserSummary CurrentUser { get; private set; } = new("", "", Roles.User, false, DateTime.UtcNow);

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var summary = await userService.GetSummaryAsync(userId);
        if (summary is null)
            return Redirect("/login");

        CurrentUser = summary;
        return Page();
    }
}
