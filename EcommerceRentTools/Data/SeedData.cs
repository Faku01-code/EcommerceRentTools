using EcommerceRentTools.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRentTools.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        if (context.Database.IsRelational())
            await context.Database.MigrateAsync();
        else
            await context.Database.EnsureCreatedAsync();
        foreach (var role in new[] { "User", "Admin" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        const string adminEmail = "admin@renttools.local";
        const string adminPassword = "Admin123!";
        const string adminFirstName = "Administrador";
        const string adminLastName = "RentTools";
        const string adminPhone = "095678398";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, adminPassword);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
            await userManager.AddToRoleAsync(admin, "Admin");

        if (admin.PhoneNumber != adminPhone)
        {
            admin.PhoneNumber = adminPhone;
            admin.PhoneNumberConfirmed = true;
            await userManager.UpdateAsync(admin);
        }

        var adminProfile = await context.UserProfiles.FirstOrDefaultAsync(profile => profile.UserId == admin.Id);
        if (adminProfile is null)
        {
            context.UserProfiles.Add(new UserProfile { UserId = admin.Id, FirstName = adminFirstName, LastName = adminLastName, PhoneNumber = adminPhone });
            await context.SaveChangesAsync();
        }

        if (!await context.Tools.AnyAsync())
        {
            context.Tools.AddRange(
                new Tool { Name = "Taladro percutor", Description = "Potencia y precisión para perforar hormigón, madera y metal.", PricePerDay = 450, Stock = 4, ImageUrl = "/uploads/tools/default-tool.svg" },
                new Tool { Name = "Amoladora angular", Description = "Ideal para cortar, desbastar y pulir distintos materiales.", PricePerDay = 350, Stock = 6, ImageUrl = "/uploads/tools/default-tool.svg" },
                new Tool { Name = "Hidrolavadora", Description = "Limpieza profunda para patios, vehículos y superficies exteriores.", PricePerDay = 700, Stock = 2, ImageUrl = "/uploads/tools/default-tool.svg" });
            await context.SaveChangesAsync();
        }
    }
}
