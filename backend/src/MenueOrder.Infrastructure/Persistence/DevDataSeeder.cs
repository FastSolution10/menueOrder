using MenueOrder.Application.Common;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MenueOrder.Infrastructure.Persistence;

/// <summary>
/// Development-only convenience seeder: creates one demo restaurant/branch/station and one
/// staff user per <see cref="Role"/> so a fresh dev database has ready-to-use logins.
/// Never runs outside Development, and is a no-op if the demo restaurant already exists.
/// </summary>
public static class DevDataSeeder
{
    public const string DemoRestaurantName = "Demo Restaurant";
    public const string SeedPassword = "Demo@12345";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DevDataSeeder).FullName!);

        var alreadySeeded = await context.Restaurants.AnyAsync(r => r.Name == DemoRestaurantName, cancellationToken);
        if (alreadySeeded)
        {
            return;
        }

        var restaurant = new Restaurant
        {
            Name = DemoRestaurantName,
            DefaultCurrency = "EGP",
        };
        context.Restaurants.Add(restaurant);

        var branch = new Branch
        {
            RestaurantId = restaurant.Id,
            Restaurant = restaurant,
            Name = "Main Branch",
            Address = "123 Demo Street",
            City = "Cairo",
            TaxRatePercent = 14,
            ServiceChargePercent = 12,
        };
        context.Branches.Add(branch);

        var station = new Station
        {
            BranchId = branch.Id,
            Branch = branch,
            Name = "Main Station",
        };
        context.Stations.Add(station);

        var users = new[]
        {
            CreateUser(restaurant, "owner@demo.local", "Demo Owner", passwordHasher,
                new StaffAssignment { Role = Role.Owner, BranchId = null }),
            CreateUser(restaurant, "admin@demo.local", "Demo Admin", passwordHasher,
                new StaffAssignment { Role = Role.Admin, BranchId = branch.Id, Branch = branch }),
            CreateUser(restaurant, "captain@demo.local", "Demo Captain", passwordHasher,
                new StaffAssignment { Role = Role.Captain, BranchId = branch.Id, Branch = branch }),
            CreateUser(restaurant, "kitchen@demo.local", "Demo Kitchen", passwordHasher,
                new StaffAssignment { Role = Role.Kitchen, BranchId = branch.Id, Branch = branch, Stations = { station } }),
        };
        context.StaffUsers.AddRange(users);

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Seeded demo staff users (password for all: {Password}): {Emails}",
            SeedPassword,
            string.Join(", ", users.Select(u => u.Email)));
    }

    private static StaffUser CreateUser(
        Restaurant restaurant,
        string email,
        string name,
        IPasswordHasher passwordHasher,
        StaffAssignment assignment)
    {
        var user = new StaffUser
        {
            RestaurantId = restaurant.Id,
            Restaurant = restaurant,
            Name = name,
            Email = email,
            PasswordHash = passwordHasher.Hash(SeedPassword),
            Status = StaffUserStatus.Active,
        };
        user.Assignments.Add(assignment);
        return user;
    }
}
