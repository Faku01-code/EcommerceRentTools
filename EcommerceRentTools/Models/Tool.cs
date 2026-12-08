using System.ComponentModel.DataAnnotations;

namespace EcommerceRentTools.Models;

public class Tool
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(600)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 999999)]
    public decimal PricePerDay { get; set; }

    [Range(0, 999999)]
    public int Stock { get; set; }

    [Required, StringLength(300)]
    public string ImageUrl { get; set; } = "/uploads/tools/default-tool.svg";

    public bool IsAvailable => Stock > 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
