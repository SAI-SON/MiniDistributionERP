using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using DistributionERP.Models;

namespace DistributionERP.Data.Seed;

public static class AdminSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        IConfiguration configuration,
        CancellationToken ct = default)
    {
        // Do not create another admin if a user already exists.
        if (await context.Users.AnyAsync(ct))
            return;

        var username = configuration["Seed:AdminUsername"];
        var password = configuration["Seed:AdminPassword"];

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Admin seed username and password are required.");
        }

        if (password.Length < 12)
        {
            throw new InvalidOperationException(
                "Admin password must have at least 12 characters.");
        }

        var admin = new User
        {
            Username = username.Trim().ToLowerInvariant(),
            FullName = "Administrator",
            IsActive = true,
            TokenVersion = 0,
            CreatedAt = DateTime.UtcNow
        };

        var passwordHasher = new PasswordHasher<User>();

        admin.PasswordHash = passwordHasher.HashPassword(
            admin, password);

        await context.Users.AddAsync(admin, ct);

        await context.SaveChangesAsync(ct);
    }
}
