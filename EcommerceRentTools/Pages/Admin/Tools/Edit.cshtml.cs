using EcommerceRentTools.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRentTools.Pages.Admin.Tools;

[Authorize(Roles = "Admin")]
public class EditModel(ApplicationDbContext context, IWebHostEnvironment environment) : ToolFormModel
{
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var tool = await context.Tools.FindAsync(id); if (tool is null) return NotFound();
        Input = new ToolInput { Id = tool.Id, Name = tool.Name, Description = tool.Description, PricePerDay = tool.PricePerDay, Stock = tool.Stock }; return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var tool = await context.Tools.FirstOrDefaultAsync(x => x.Id == Input.Id); if (tool is null) return NotFound();
        tool.Name = Input.Name; tool.Description = Input.Description; tool.PricePerDay = Input.PricePerDay; tool.Stock = Input.Stock;
        var image = await SaveImageAsync(Input.Image, environment); if (image is not null) tool.ImageUrl = image;
        await context.SaveChangesAsync(); TempData["Success"] = "Herramienta actualizada correctamente."; return RedirectToPage("Index");
    }
}
