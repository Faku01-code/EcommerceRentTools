using EcommerceRentTools.Data;
using EcommerceRentTools.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRentTools.Pages.Admin.Tools;

[Authorize(Roles = "Admin")]
public class DeleteModel(ApplicationDbContext context) : PageModel
{
    [BindProperty] public int Id { get; set; }
    public Tool? Tool { get; private set; }
    public async Task<IActionResult> OnGetAsync(int id) { Id = id; Tool = await context.Tools.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id); return Tool is null ? NotFound() : Page(); }
    public async Task<IActionResult> OnPostAsync() { var tool = await context.Tools.FindAsync(Id); if (tool is not null) { context.Tools.Remove(tool); await context.SaveChangesAsync(); TempData["Success"] = "Herramienta eliminada correctamente."; } return RedirectToPage("Index"); }
}
