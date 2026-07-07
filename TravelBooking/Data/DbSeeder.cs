using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TravelBooking.Identity;
using TravelBooking.Models;

namespace TravelBooking.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var context = services.GetRequiredService<ApplicationDbContext>();

        // 1. роли
        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new IdentityRole("Admin"));

        // 2. админ пользователь
        var adminEmail = "admin@local";

        var user = await userManager.FindByEmailAsync(adminEmail);

        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail
            };

            await userManager.CreateAsync(user, "Admin123!");
            await userManager.AddToRoleAsync(user, "Admin");
        }

        if (!await context.BusTypes.AnyAsync())
        {
            context.BusTypes.AddRange(
                new BusType
                {
                    Id = Guid.NewGuid(),
                    Name = "Микроавтобус 18 мест",
                    SeatCount = 18,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                },
                new BusType
                {
                    Id = Guid.NewGuid(),
                    Name = "Туристический 45 мест",
                    SeatCount = 45,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                },
                new BusType
                {
                    Id = Guid.NewGuid(),
                    Name = "Большой автобус 53 места",
                    SeatCount = 53,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                });

            await context.SaveChangesAsync();
        }
    }
}
