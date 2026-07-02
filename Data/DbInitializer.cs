using System;
using System.Linq;
using RizkPlatform.Models;

namespace RizkPlatform.Data;

public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context)
    {
        // 1. Seed default categories if none exist
        if (!context.Categories.Any())
        {
            var categories = new[]
            {
                new Category { Name = "Plumbing", Description = "Leak repairs, pipe installations, and bathroom fixtures." },
                new Category { Name = "Electrical Work", Description = "Wiring, outlet repairs, lighting installations, and safety diagnostics." },
                new Category { Name = "Home Cleaning", Description = "Deep home cleaning, carpet washing, and general maintenance." },
                new Category { Name = "HVAC / AC Services", Description = "Air conditioning maintenance, heating repair, and thermostat setup." },
                new Category { Name = "Carpentry & Furniture", Description = "Furniture assembly, cabinet installation, and custom woodwork." },
                new Category { Name = "Painting & Decorating", Description = "Interior/exterior painting, drywall repair, and finishing touches." }
            };

            context.Categories.AddRange(categories);
            context.SaveChanges();
        }

        // 2. Seed default admin user if none exist
        if (!context.Users.Any(u => u.Role == UserRole.Admin))
        {
            var admin = new User
            {
                FullName = "System Administrator",
                Phone = "0000000000",
                Password = "admin123",
                Role = UserRole.Admin,
                Location = "Admin HQ",
                Latitude = 30.0444,
                Longitude = 31.2357,
                IsVerified = true,
                CreatedAt = DateTime.UtcNow
            };
            context.Users.Add(admin);
            context.SaveChanges();

            // Initialize Wallet for Admin
            var wallet = new Wallet
            {
                UserId = admin.Id,
                AvailableBalance = 0.00m,
                FrozenBalance = 0.00m
            };
            context.Wallets.Add(wallet);
            context.SaveChanges();
        }
    }
}
