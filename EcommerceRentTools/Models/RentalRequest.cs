using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceRentTools.Models;

public enum RentalRequestStatus { Pending, Approved, Rejected, Cancelled, Returned }

public class RentalRequest
{
    public int Id { get; set; }
    public int ToolId { get; set; }
    public Tool Tool { get; set; } = null!;
    [Required] public string UserId { get; set; } = string.Empty;
    public IdentityUser User { get; set; } = null!;
    [Range(1, 999)] public int Quantity { get; set; }
    public DateTime PickupAt { get; set; }
    public DateTime ReturnAt { get; set; }
    public decimal PricePerDay { get; set; }
    public RentalRequestStatus Status { get; set; } = RentalRequestStatus.Pending;
    public bool StockReserved { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAtUtc { get; set; }
    public string? AdminNote { get; set; }
    [NotMapped] public UserProfile? UserProfile { get; set; }
    public decimal EstimatedTotal => PricePerDay * Quantity * Math.Max(1, (ReturnAt.Date - PickupAt.Date).Days);
}
