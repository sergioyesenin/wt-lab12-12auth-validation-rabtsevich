using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_rabtsevich.Data;
using wt_lab12_12auth_validation_rabtsevich.Models;

namespace wt_lab12_12auth_validation_rabtsevich.Pages;

public class LoginModel(AppDbContext db, IPasswordHasher<User> passwordHasher) : PageModel
{
    public const string SessionKey = "UserLogin";

    [BindProperty]
    [Display(Name = "Логин")]
    [Required(ErrorMessage = "Введите логин")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен содержать от 3 до 50 символов")]
    public string Login { get; set; } = string.Empty;

    [BindProperty]
    [Display(Name = "Пароль")]
    [Required(ErrorMessage = "Введите пароль")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "Пароль должен содержать от 4 до 100 символов")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await db.Users.AsNoTracking()
            .FirstOrDefaultAsync(user => user.Login == Login, cancellationToken);

        if (user is null ||
            passwordHasher.VerifyHashedPassword(user, user.PasswordHash, Password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль.");
            return Page();
        }

        await HttpContext.Session.LoadAsync(cancellationToken);
        HttpContext.Session.SetString(SessionKey, user.Login);
        return RedirectToPage("/Profile");
    }
}
