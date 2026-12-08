using Microsoft.AspNetCore.Mvc.RazorPages;
using EcommerceRentTools.Data;
using EcommerceRentTools.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRentTools.Pages
{
public class IndexModel(ApplicationDbContext context, UserManager<IdentityUser> userManager) : PageModel
{
    public int CartQuantity { get; private set; }

    public async Task OnGetAsync()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = userManager.GetUserId(User);
            CartQuantity = await context.RentalRequests.Where(request => request.UserId == userId && (request.Status == RentalRequestStatus.Pending || request.Status == RentalRequestStatus.Approved)).SumAsync(request => (int?)request.Quantity) ?? 0;
        }
    }
}
}
