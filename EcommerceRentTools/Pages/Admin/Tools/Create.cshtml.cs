using System.ComponentModel.DataAnnotations;
using EcommerceRentTools.Data;
using EcommerceRentTools.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceRentTools.Pages.Admin.Tools;

[Authorize(Roles = "Admin")]
public class CreateModel(ApplicationDbContext context, IWebHostEnvironment environment) : ToolFormModel
{
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var imageUrl = await SaveImageAsync(Input.Image, environment) ?? "/uploads/tools/default-tool.svg";
        context.Tools.Add(new Tool { Name = Input.Name, Description = Input.Description, PricePerDay = Input.PricePerDay, Stock = Input.Stock, ImageUrl = imageUrl });
        await context.SaveChangesAsync(); TempData["Success"] = "Herramienta agregada correctamente."; return RedirectToPage("Index");
    }
}

public abstract class ToolFormModel : PageModel
{
    [BindProperty] public ToolInput Input { get; set; } = new();
    public class ToolInput
    {
        public int Id { get; set; }
        [Required, StringLength(120), Display(Name = "Nombre")] public string Name { get; set; } = string.Empty;
        [Required, StringLength(600), Display(Name = "Descripción")] public string Description { get; set; } = string.Empty;
        [Range(0.01, 999999), Display(Name = "Precio por día")] public decimal PricePerDay { get; set; }
        [Range(0, 999999), Display(Name = "Stock")] public int Stock { get; set; }
        [Display(Name = "Imagen")] public IFormFile? Image { get; set; }
    }
    protected static async Task<string?> SaveImageAsync(IFormFile? image, IWebHostEnvironment environment)
    {
        if (image is null || image.Length == 0) return null;
        if (image.Length > 5 * 1024 * 1024) return null;
        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(extension)) return null;
        var folder = Path.Combine(environment.WebRootPath, "uploads", "tools"); Directory.CreateDirectory(folder);
        var fileName = $"{Guid.NewGuid():N}{extension}"; using var stream = System.IO.File.Create(Path.Combine(folder, fileName)); await image.CopyToAsync(stream);
        return $"/uploads/tools/{fileName}";
    }
}
