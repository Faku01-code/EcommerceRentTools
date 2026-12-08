using System.ComponentModel.DataAnnotations;
using EcommerceRentTools.Data;
using EcommerceRentTools.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EcommerceRentTools.Pages;

[Authorize]
public class RentalCartModel(ApplicationDbContext context, UserManager<IdentityUser> userManager, IOptions<WhatsAppOptions> whatsapp) : PageModel
{
    [BindProperty(SupportsGet = true)] public int? ToolId { get; set; }
    [BindProperty] public RentalInput Input { get; set; } = new();
    public Tool? SelectedTool { get; private set; }
    public IReadOnlyList<RentalRequest> Requests { get; private set; } = [];
    public string? WhatsAppLink { get; private set; }
    public IEnumerable<RentalRequest> ActiveRequests => Requests.Where(r => r.Status is RentalRequestStatus.Pending or RentalRequestStatus.Approved);
    public int CartQuantity => ActiveRequests.Sum(r => r.Quantity);
    public decimal CartTotal => ActiveRequests.Sum(r => r.EstimatedTotal);
    public UserProfile? CurrentProfile { get; private set; }
    public async Task OnGetAsync()
    {
        await LoadRequestsAsync();
        CurrentProfile = await context.UserProfiles.AsNoTracking().FirstOrDefaultAsync(profile => profile.UserId == userManager.GetUserId(User));
        if (ToolId is not null) SelectedTool = await context.Tools.AsNoTracking().FirstOrDefaultAsync(t => t.Id == ToolId);
        WhatsAppLink = ActiveRequests.Any() ? BuildWhatsAppLink(whatsapp.Value, Request) : null;
    }
    public async Task<IActionResult> OnPostAsync()
    {
        SelectedTool = await context.Tools.AsNoTracking().FirstOrDefaultAsync(t => t.Id == Input.ToolId);
        if (SelectedTool is null) return NotFound();
        if (Input.PickupAt.Date < DateTime.Today) ModelState.AddModelError("Input.PickupAt", "La fecha de retiro no puede ser anterior a hoy.");
        if (Input.ReturnAt.Date < Input.PickupAt.Date) ModelState.AddModelError("Input.ReturnAt", "La devolución debe ser posterior al retiro.");
        if (!ModelState.IsValid) { await LoadRequestsAsync(); return Page(); }
        var request = new RentalRequest { ToolId = SelectedTool.Id, UserId = userManager.GetUserId(User)!, Quantity = Input.Quantity, PickupAt = Input.PickupAt.Date, ReturnAt = Input.ReturnAt.Date, PricePerDay = SelectedTool.PricePerDay };
        context.RentalRequests.Add(request);
        await context.SaveChangesAsync();
        await LoadRequestsAsync();
        WhatsAppLink = ActiveRequests.Any() ? BuildWhatsAppLink(whatsapp.Value, Request) : null;
        return Page();
    }

    public async Task<IActionResult> OnPostConfirmAsync()
    {
        var userId = userManager.GetUserId(User)!;
        await using var transaction = await context.Database.BeginTransactionAsync();
        var requests = await context.RentalRequests.Include(request => request.Tool)
            .Where(request => request.UserId == userId && request.Status == RentalRequestStatus.Pending)
            .ToListAsync();

        foreach (var group in requests.GroupBy(request => request.ToolId))
        {
            var quantity = group.Where(request => !request.StockReserved).Sum(request => request.Quantity);
            var tool = group.First().Tool;
            if (tool.Stock < quantity)
            {
                TempData["CartError"] = $"No hay stock suficiente para {tool.Name}. Revisá tu carrito.";
                await transaction.RollbackAsync();
                return RedirectToPage();
            }

            tool.Stock -= quantity;
            foreach (var request in group.Where(request => !request.StockReserved)) request.StockReserved = true;
        }

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["CartConfirmed"] = "En el plazo de 24 horas un administrador verificará tu carrito. Esto puede tardar más o menos, por favor sea paciente. ¡Gracias!";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var userId = userManager.GetUserId(User)!;
        var request = await context.RentalRequests.Include(item => item.Tool).FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId && item.Status == RentalRequestStatus.Pending && !item.StockReserved);
        if (request is not null)
        {
            if (request.StockReserved) request.Tool.Stock += request.Quantity;
            context.RentalRequests.Remove(request);
            await context.SaveChangesAsync();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCheckoutAsync()
    {
        await LoadRequestsAsync();
        if (!ActiveRequests.Any()) return Page();

        WhatsAppLink = BuildWhatsAppLink(whatsapp.Value, Request);
        return Page();
    }
    private async Task LoadRequestsAsync() { var userId = userManager.GetUserId(User)!; Requests = await context.RentalRequests.AsNoTracking().Include(r => r.Tool).Where(r => r.UserId == userId).OrderByDescending(r => r.CreatedAtUtc).ToListAsync(); }
    private string BuildWhatsAppLink(WhatsAppOptions options, HttpRequest httpRequest)
    {
        var products = ActiveRequests.Select(request =>
        {
            var pickup = request.PickupAt.Date.AddHours(9);
            var returnAt = request.ReturnAt.Date.AddHours(18);
            var productUrl = $"{httpRequest.Scheme}://{httpRequest.Host}/Catalog#tool-{request.ToolId}";
            return $"*Herramienta:* {request.Tool.Name}\n*Cantidad:* {request.Quantity}\n*Retiro:* {pickup:dd/MM/yyyy HH:mm}\n*Devolución:* {returnAt:dd/MM/yyyy HH:mm}\n*Precio por día:* ${request.PricePerDay:N0}\n*Total estimado:* ${request.EstimatedTotal:N0}\n*Ver producto:* {productUrl}\n\nMi solicitud quedó pendiente de confirmación. ¡Gracias!";
        });
        var profile = CurrentProfile ?? context.UserProfiles.AsNoTracking().FirstOrDefault(profile => profile.UserId == userManager.GetUserId(User));
        var customer = profile is null ? string.Empty : $"\n\n*Cliente:* {profile.FullName}\n*Teléfono:* {profile.PhoneNumber}";
        var message = $"Hola, quiero solicitar el alquiler de una(s) herramienta(s).{customer}\n\n{string.Join("\n\n", products)}";
        return $"https://wa.me/{options.InternationalPhoneNumber}?text={Uri.EscapeDataString(message)}";
    }
    public class RentalInput
    {
        [HiddenInput] public int ToolId { get; set; }
        [Range(1, 999, ErrorMessage = "La cantidad debe ser mayor a cero.")] public int Quantity { get; set; } = 1;
        [Required, DataType(DataType.Date), Display(Name = "Fecha de retiro")] public DateTime PickupAt { get; set; } = DateTime.Today.AddDays(1);
        [Required, DataType(DataType.Date), Display(Name = "Fecha de devolución")] public DateTime ReturnAt { get; set; } = DateTime.Today.AddDays(2);
    }
}
