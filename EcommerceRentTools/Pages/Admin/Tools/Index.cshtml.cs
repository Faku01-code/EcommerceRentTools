using EcommerceRentTools.Data;
using EcommerceRentTools.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRentTools.Pages.Admin.Tools;

[Authorize(Roles = "Admin")]
public class IndexModel(ApplicationDbContext context) : PageModel
{
    public IList<Tool> Tools { get; private set; } = [];
    public async Task OnGetAsync() => Tools = await context.Tools.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync();
}
