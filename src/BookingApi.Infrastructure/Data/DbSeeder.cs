using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BookingApi.Application.Services.Hash;
using BookingApi.Domain.Entity;

namespace BookingApi.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        var db = serviceProvider.GetRequiredService<DataContext>();
        var passwordService = serviceProvider.GetRequiredService<IPasswordService>();

        await db.Database.EnsureCreatedAsync();

        if (!await db.Roles.AnyAsync())
        {
            db.Roles.AddRange(
                new Role { Name = RoleNames.Admin },
                new Role { Name = RoleNames.User });
            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync())
        {
            var adminRole = await db.Roles.FirstAsync(r => r.Name == RoleNames.Admin);
            var admin = new User
            {
                Email = configuration["Admin:Email"]!.ToLowerInvariant(),
                FullName = "Administrator",
                RoleId = adminRole.Id,
                IsEmailConfirmed = true,
                PasswordHash = passwordService.Hash(configuration["Admin:Password"]!)
            };
            db.Users.Add(admin);
            await db.SaveChangesAsync();
        }

        if (!await db.Categories.AnyAsync())
        {
            var rooms = new ResourceCategory { Name = "Meeting rooms" };
            var desks = new ResourceCategory { Name = "Desks" };
            db.Categories.AddRange(rooms, desks);
            db.Resources.AddRange(
                new Resource { Name = "Room A", Description = "Projector, whiteboard", Capacity = 8, Category = rooms },
                new Resource { Name = "Room B", Description = "Small room for calls", Capacity = 4, Category = rooms },
                new Resource { Name = "Desk 1", Description = "Window side", Capacity = 1, Category = desks });
            await db.SaveChangesAsync();
        }
    }
}
