using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceRentTools.Pages.Account;

public class LoginModel(SignInManager<IdentityUser> signInManager) : PageModel
{
    [BindProperty] public LoginInput Input { get; set; } = new();

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!ModelState.IsValid) return Page();
        var result = await signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, false);
        if (result.Succeeded)
        {
            var user = await signInManager.UserManager.FindByEmailAsync(Input.Email);
            if (user is not null && await signInManager.UserManager.IsInRoleAsync(user, "Admin")) return RedirectToPage("/Admin/Tools/Index");
            return LocalRedirect(returnUrl ?? "/");
        }
        ModelState.AddModelError(string.Empty, "El correo o la contraseña no son correctos.");
        return Page();
    }

    public class LoginInput
    {
        [Required, EmailAddress, Display(Name = "Correo electrónico")] public string Email { get; set; } = string.Empty;
        [Required, DataType(DataType.Password), Display(Name = "Contraseña")] public string Password { get; set; } = string.Empty;
        [Display(Name = "Recordarme")] public bool RememberMe { get; set; }
    }
}
