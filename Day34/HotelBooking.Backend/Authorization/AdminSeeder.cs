using HotelBooking.Data;
using HotelBooking.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Authorization;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";
}

/// <summary>Creates the database (if missing), the two roles and the default admin account at startup.</summary>
public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("AdminSeeder");
        var config = services.GetRequiredService<IConfiguration>();

        var db = services.GetRequiredService<ApplicationDbContext>();
        // Quick start without migrations. Once you add migrations (dotnet ef migrations add Initial),
        // replace this line with: await db.Database.MigrateAsync();
        await db.Database.MigrateAsync();

        // EnsureCreated does nothing when the database already contains other tables.
        // Fail with a clear message instead of a confusing "Invalid object name" error later.
        try
        {
            await db.Roles.AnyAsync();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "The database exists but does not contain the Identity tables (AspNetRoles ...). " +
                "Use a new database name in ConnectionStrings:DefaultConnection, or drop the old database, then run again.", ex);
        }

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { Roles.Admin, Roles.Customer })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var email = config["AdminSeed:Email"];
        var password = config["AdminSeed:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("AdminSeed:Email / AdminSeed:Password not configured - no admin user created.");
            return;
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = config["AdminSeed:FullName"] ?? "System Admin"
            };

            var created = await userManager.CreateAsync(admin, password);
            if (!created.Succeeded)
            {
                logger.LogError("Could not create admin user: {Errors}", string.Join("; ", created.Errors.Select(e => e.Description)));
                return;
            }
            logger.LogInformation("Seeded admin user {Email}", email);
        }

        if (!await userManager.IsInRoleAsync(admin, Roles.Admin))
            await userManager.AddToRoleAsync(admin, Roles.Admin);
    }
}
