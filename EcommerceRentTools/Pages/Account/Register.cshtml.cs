using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EcommerceRentTools.Data;
using EcommerceRentTools.Models;

namespace EcommerceRentTools.Pages.Account;

public class RegisterModel(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, ApplicationDbContext context) : PageModel
{
    [BindProperty] public RegisterInput Input { get; set; } = new();
    public class RegisterInput
    {
        [Required, EmailAddress, Display(Name = "Correo electrónico")] public string Email { get; set; } = string.Empty;
        [Required, StringLength(80), Display(Name = "Nombre")] public string FirstName { get; set; } = string.Empty;
        [Required, StringLength(80), Display(Name = "Apellido")] public string LastName { get; set; } = string.Empty;
        [Required, Phone, StringLength(30), Display(Name = "Número de teléfono")] public string PhoneNumber { get; set; } = string.Empty;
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
        context.UserProfiles.Add(new UserProfile { UserId = user.Id, FirstName = Input.FirstName.Trim(), LastName = Input.LastName.Trim(), PhoneNumber = Input.PhoneNumber.Trim() });
        await context.SaveChangesAsync();
        await signInManager.SignInAsync(user, false);
        return RedirectToPage("/Index");
    }
}
