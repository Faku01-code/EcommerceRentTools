using System.ComponentModel.DataAnnotations;

namespace EcommerceRentTools.Models;

public class Visit
{
    public int Id { get; set; }

    [Required, StringLength(64)]
    public string VisitorId { get; set; } = string.Empty;

    public DateTime VisitedAtUtc { get; set; } = DateTime.UtcNow;
}
