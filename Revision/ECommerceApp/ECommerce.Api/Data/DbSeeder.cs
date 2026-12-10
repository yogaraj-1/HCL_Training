using ECommerce.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAdminAsync(
        ApplicationDbContext context,
        IConfiguration configuration)
    {
        string email = configuration["Admin:Email"]!;
        string password = configuration["Admin:Password"]!;

        if (await context.Users.AnyAsync(u => u.Email == email))
            return;

        var passwordHasher = new PasswordHasher<User>();

        var admin = new User
        {
            Name = "System Admin",
            Email = email.Trim().ToLowerInvariant(),
            Role = "Admin",
            IsActive = true
        };

        admin.PasswordHash = passwordHasher.HashPassword(
            admin,
            password
        );

        context.Users.Add(admin);
        await context.SaveChangesAsync();
    }
}