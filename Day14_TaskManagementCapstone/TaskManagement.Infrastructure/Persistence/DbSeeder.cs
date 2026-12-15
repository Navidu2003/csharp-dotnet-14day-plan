using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher passwordHasher)
    {
        await db.Database.EnsureCreatedAsync();

        if (!await db.Users.AnyAsync())
        {
            var admin = new AppUser
            {
                FullName = "System Admin",
                Email = "admin@taskflow.local",
                PasswordHash = passwordHasher.Hash("Admin@123"),
                Role = "Admin"
            };
            var devUser = new AppUser
            {
                FullName = "Navidu Developer",
                Email = "navidu@taskflow.local",
                PasswordHash = passwordHasher.Hash("User@123"),
                Role = "User"
            };
            db.Users.AddRange(admin, devUser);
            await db.SaveChangesAsync();

            var project = new Project
            {
                Name = "Day 14 Capstone API",
                Description = "Clean Architecture .NET 10 Task Management System"
            };
            db.Projects.Add(project);
            await db.SaveChangesAsync();

            db.Tasks.Add(new TaskItem
            {
                Title = "Configure JWT & RBAC Policies",
                Description = "Verify Admin-only delete and authenticated task creation.",
                Priority = TaskPriority.High,
                Status = TaskItemStatus.InProgress,
                ProjectId = project.Id,
                AssignedUserId = devUser.Id,
                DueDateUtc = DateTime.UtcNow.AddDays(3)
            });
            await db.SaveChangesAsync();
        }
    }
}
