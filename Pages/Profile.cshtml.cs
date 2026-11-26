using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace wt_lab12_12auth_validation_rabtsevich.Pages;

[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public class ProfileModel : PageModel
{
    public string? UserLogin { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        await HttpContext.Session.LoadAsync(cancellationToken);
        UserLogin = HttpContext.Session.GetString(LoginModel.SessionKey);
        return UserLogin is null ? RedirectToPage("/Login") : Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        await HttpContext.Session.LoadAsync(cancellationToken);
        HttpContext.Session.Clear();
        return RedirectToPage("/Login");
    }
}
