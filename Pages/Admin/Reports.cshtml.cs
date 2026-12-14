using InterlockBlock.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InterlockBlock.Pages.Admin;

[Authorize]
public sealed class ReportsModel(ContactStore contactStore) : PageModel
{
    public ContactReport Report { get; private set; } = new(0, 0, []);

    public async Task OnGetAsync()
    {
        Report = await contactStore.GetReportAsync();
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await HttpContext.SignOutAsync();
        return RedirectToPage("/Admin/Index");
    }
}
