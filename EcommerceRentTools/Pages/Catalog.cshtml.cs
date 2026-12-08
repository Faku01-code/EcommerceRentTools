using EcommerceRentTools.Data;
using EcommerceRentTools.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EcommerceRentTools.Pages;

public class CatalogModel(ApplicationDbContext context, IOptions<WhatsAppOptions> options) : PageModel
{
    public IReadOnlyList<Tool> Tools { get; private set; } = [];
    public string WhatsAppPhone { get; } = options.Value.InternationalPhoneNumber;

    public async Task OnGetAsync()
    {
        Tools = await context.Tools.AsNoTracking().OrderBy(tool => tool.Name).ToListAsync();
    }
}
