using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Data;

public static class DbInitializer
{
    public static readonly string[] Roles = { "Requester", "SupportAgent", "Administrator" };

    public static async Task SeedAsync(IServiceProvider services, bool seedDemoUsers = false)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // 1. Seed Roles
        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. Seed Dev Accounts only in Development (one per role)
        if (seedDemoUsers)
        {
            await SeedUserAsync(userManager, "admin@ticketing.local", "Admin@12345", "System Administrator", "Administration", "Administrator");
            await SeedUserAsync(userManager, "agent@ticketing.local", "Agent@12345", "Support Agent", "IT & Facilities", "SupportAgent");
            await SeedUserAsync(userManager, "user@ticketing.local", "User@12345", "Demo Requester", "Computer Science", "Requester");
        }

        // 3. Seed Starter Categories
        if (!await context.TicketCategory.AnyAsync())
        {
            context.TicketCategory.AddRange(
                new TicketCategory { Name = "IT & Network", Description = "Wi-Fi, lab PCs, software, and projectors", IsActive = true },
                new TicketCategory { Name = "Electrical", Description = "Lighting, outlets, and power issues", IsActive = true },
                new TicketCategory { Name = "Plumbing", Description = "Leaks, water supply, and restroom maintenance", IsActive = true },
                new TicketCategory { Name = "HVAC", Description = "Air conditioning, heating, and ventilation", IsActive = true },
                new TicketCategory { Name = "General Maintenance", Description = "Doors, furniture, and general facility repairs", IsActive = true }
            );
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string fullName,
        string department,
        string role)
    {
        if (await userManager.FindByEmailAsync(email) is not null)
            return;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            Department = department,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}