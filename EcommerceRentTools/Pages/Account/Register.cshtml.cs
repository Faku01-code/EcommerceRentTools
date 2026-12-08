using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceRentTools.Pages.Account;

public class RegisterModel(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager) : PageModel
{
    [BindProperty] public RegisterInput Input { get; set; } = new();
    public class RegisterInput
    {
        [Required, EmailAddress, Display(Name = "Correo electrónico")] public string Email { get; set; } = string.Empty;
        [Required, StringLength(100, MinimumLength = 6), DataType(DataType.Password), Display(Name = "Contraseña")] public string Password { get; set; } = string.Empty;
        [Required, Compare(nameof(Password)), DataType(DataType.Password), Display(Name = "Confirmar contraseña")] public string ConfirmPassword { get; set; } = string.Empty;
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var user = new IdentityUser { UserName = Input.Email, Email = Input.Email, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, Input.Password);
        if (!result.Succeeded) { foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description); return Page(); }
        await userManager.AddToRoleAsync(user, "User");
        await signInManager.SignInAsync(user, false);
        return RedirectToPage("/Index");
    }
}
