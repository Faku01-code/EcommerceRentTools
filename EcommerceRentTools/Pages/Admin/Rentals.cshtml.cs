using EcommerceRentTools.Data;
using EcommerceRentTools.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRentTools.Pages.Admin;

[Authorize(Roles = "Admin")]
public class RentalsModel(ApplicationDbContext context) : PageModel
{
    public IReadOnlyList<RentalRequest> Requests { get; private set; } = [];
    public string? ErrorMessage { get; private set; }
    public IEnumerable<RentalRequest> Pending => Requests.Where(r => r.Status == RentalRequestStatus.Pending);
    public IEnumerable<RentalRequest> Accepted => Requests.Where(r => r.Status == RentalRequestStatus.Approved && r.ReturnAt.Date > DateTime.Today);
    public IEnumerable<RentalRequest> ToReturn => Requests.Where(r => r.Status == RentalRequestStatus.Approved && r.ReturnAt.Date <= DateTime.Today);
    public IEnumerable<RentalRequest> Returned => Requests.Where(r => r.Status == RentalRequestStatus.Returned);
    public IEnumerable<RentalRequest> Cancelled => Requests.Where(r => r.Status == RentalRequestStatus.Cancelled);
    public async Task OnGetAsync() => await LoadRequestsAsync();
    public async Task<IActionResult> OnPostAsync(int id, RentalRequestStatus action)
    {
        var request = await context.RentalRequests.Include(item => item.Tool).FirstOrDefaultAsync(item => item.Id == id);
        if (request is null) return NotFound();
        if (action == RentalRequestStatus.Approved && request.Status == RentalRequestStatus.Pending)
        {
            if (!request.StockReserved) { ErrorMessage = $"La solicitud de {request.Tool.Name} no tiene stock reservado. Confirmá el carrito antes de aprobarla."; await LoadRequestsAsync(); return Page(); }
            request.Status = RentalRequestStatus.Approved;
        }
        else if (action == RentalRequestStatus.Rejected && request.Status == RentalRequestStatus.Pending) request.Status = RentalRequestStatus.Rejected;
        else if (action == RentalRequestStatus.Cancelled && request.Status == RentalRequestStatus.Approved) { if (request.StockReserved) { request.Tool.Stock += request.Quantity; request.StockReserved = false; } request.Status = RentalRequestStatus.Cancelled; }
        else if (action == RentalRequestStatus.Returned && request.Status == RentalRequestStatus.Approved) { if (request.StockReserved) { request.Tool.Stock += request.Quantity; request.StockReserved = false; } request.Status = RentalRequestStatus.Returned; }
        else { ErrorMessage = "La solicitud ya no se encuentra en un estado válido para esa acción."; await LoadRequestsAsync(); return Page(); }
        request.ReviewedAtUtc = DateTime.UtcNow; await context.SaveChangesAsync(); TempData["Success"] = "La solicitud se actualizó correctamente."; return RedirectToPage();
    }
    private async Task LoadRequestsAsync()
    {
        Requests = await context.RentalRequests.AsNoTracking().Include(request => request.Tool).Include(request => request.User).OrderByDescending(request => request.CreatedAtUtc).ToListAsync();
        var userIds = Requests.Select(request => request.UserId).Distinct().ToList();
        var profiles = await context.UserProfiles.AsNoTracking().Where(profile => userIds.Contains(profile.UserId)).ToDictionaryAsync(profile => profile.UserId);
        foreach (var request in Requests)
        {
            if (profiles.TryGetValue(request.UserId, out var profile)) request.UserProfile = profile;
        }
    }
}
