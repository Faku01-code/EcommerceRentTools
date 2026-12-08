using EcommerceRentTools.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRentTools.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext(options)
{
    public DbSet<Tool> Tools => Set<Tool>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<RentalRequest> RentalRequests => Set<RentalRequest>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Tool>().Property(tool => tool.PricePerDay).HasPrecision(10, 2);
        builder.Entity<Visit>().HasIndex(visit => visit.VisitedAtUtc);
        builder.Entity<Visit>().HasIndex(visit => visit.VisitorId);
        builder.Entity<RentalRequest>().Property(request => request.PricePerDay).HasPrecision(10, 2);
        builder.Entity<RentalRequest>().HasIndex(request => request.UserId);
        builder.Entity<RentalRequest>().HasIndex(request => request.Status);
        builder.Entity<RentalRequest>().HasOne(request => request.Tool).WithMany().HasForeignKey(request => request.ToolId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RentalRequest>().HasOne(request => request.User).WithMany().HasForeignKey(request => request.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<UserProfile>().HasIndex(profile => profile.UserId).IsUnique();
        builder.Entity<UserProfile>().HasOne(profile => profile.User).WithOne().HasForeignKey<UserProfile>(profile => profile.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
