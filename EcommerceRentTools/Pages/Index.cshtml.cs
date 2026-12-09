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
    public bool IsOpenNow { get; private set; }
    public string OpeningStatusMessage { get; private set; } = string.Empty;

    public async Task OnGetAsync()
    {
        var localTime = DateTime.Now;
        var isWeekday = localTime.DayOfWeek is not DayOfWeek.Sunday;
        IsOpenNow = isWeekday && localTime.TimeOfDay >= TimeSpan.FromHours(8) && localTime.TimeOfDay < TimeSpan.FromHours(20);
        OpeningStatusMessage = IsOpenNow
            ? "Podés acercarte hasta las 20:00."
            : localTime.DayOfWeek == DayOfWeek.Sunday
                ? "Volvemos el lunes a las 08:00."
                : localTime.TimeOfDay < TimeSpan.FromHours(8)
                    ? "Abrimos hoy a las 08:00."
                    : localTime.DayOfWeek == DayOfWeek.Saturday
                        ? "Volvemos el lunes a las 08:00."
                        : "Volvemos mañana a las 08:00.";

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = userManager.GetUserId(User);
            CartQuantity = await context.RentalRequests.Where(request => request.UserId == userId && (request.Status == RentalRequestStatus.Pending || request.Status == RentalRequestStatus.Approved)).SumAsync(request => (int?)request.Quantity) ?? 0;
        }
    }
}
}
