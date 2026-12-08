using EcommerceRentTools.Data;
using EcommerceRentTools.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;

namespace EcommerceRentTools.Pages;

public class CatalogModel(ApplicationDbContext context, IOptions<WhatsAppOptions> options, UserManager<IdentityUser> userManager) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    public IReadOnlyList<Tool> Tools { get; private set; } = [];
    public string WhatsAppPhone { get; } = options.Value.InternationalPhoneNumber;
    public int CartQuantity { get; private set; }

    public async Task OnGetAsync()
    {
        var query = context.Tools.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(tool => tool.Name.Contains(Search.Trim()));
        Tools = await query.OrderBy(tool => tool.Name).ToListAsync();
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = userManager.GetUserId(User);
            CartQuantity = await context.RentalRequests.Where(request => request.UserId == userId && (request.Status == RentalRequestStatus.Pending || request.Status == RentalRequestStatus.Approved)).SumAsync(request => (int?)request.Quantity) ?? 0;
        }
    }
}
