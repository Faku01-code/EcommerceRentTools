using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace EcommerceRentTools.Models;

public class UserProfile
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(80)] public string LastName { get; set; } = string.Empty;
    [Required, Phone, StringLength(30)] public string PhoneNumber { get; set; } = string.Empty;
    [Required] public string UserId { get; set; } = string.Empty;
    public IdentityUser User { get; set; } = null!;
    public string FullName => $"{FirstName} {LastName}";
}
