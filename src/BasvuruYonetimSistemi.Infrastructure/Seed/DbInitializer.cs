using BasvuruYonetimSistemi.Application.Interfaces;
using BasvuruYonetimSistemi.Domain.Entities;
using BasvuruYonetimSistemi.Domain.Enums;
using BasvuruYonetimSistemi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BasvuruYonetimSistemi.Infrastructure.Seed;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync())
        {
            logger.LogInformation("Seed data zaten mevcut, atlanıyor.");
            return;
        }

        var citizen1Id = Guid.NewGuid();
        var citizen2Id = Guid.NewGuid();

        var citizens = new List<Citizen>
        {
            new()
            {
                Id = citizen1Id,
                TcKimlikNo = "12345678901",
                FirstName = "Ahmet",
                LastName = "Yılmaz",
                BirthDate = DateTime.SpecifyKind(new DateTime(1985, 5, 15), DateTimeKind.Utc),
                PhoneNumber = "05321234567"
            },
            new()
            {
                Id = citizen2Id,
                TcKimlikNo = "98765432109",
                FirstName = "Ayşe",
                LastName = "Demir",
                BirthDate = DateTime.SpecifyKind(new DateTime(1990, 8, 22), DateTimeKind.Utc),
                PhoneNumber = "05339876543"
            }
        };

        var adminId = Guid.NewGuid();
        var personnelId = Guid.NewGuid();
        var citizenUserId = Guid.NewGuid();

        var users = new List<User>
        {
            new()
            {
                Id = adminId,
                UserName = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                FullName = "Sistem Yöneticisi",
                Role = UserRole.Admin,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            },
            new()
            {
                Id = personnelId,
                UserName = "uzman1",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Uzman123!"),
                FullName = "Mehmet Uzman",
                Role = UserRole.Personnel,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            },
            new()
            {
                Id = citizenUserId,
                UserName = "vatandas1",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Vatandas123!"),
                FullName = "Ahmet Yılmaz",
                Role = UserRole.Citizen,
                CitizenId = citizen1Id,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            }
        };

        var applications = new List<SupportApplication>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ApplicationNumber = $"BYS-{DateTime.UtcNow:yyyyMMdd}-0001",
                CitizenId = citizen1Id,
                SupportType = SupportType.Gida,
                Description = "Ailem için gıda desteği talep ediyorum. Gelir durumum yetersiz.",
                Status = ApplicationStatus.Pending,
                CreatedDate = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.NewGuid(),
                ApplicationNumber = $"BYS-{DateTime.UtcNow:yyyyMMdd}-0002",
                CitizenId = citizen2Id,
                SupportType = SupportType.Barinma,
                Description = "Kira ödemelerinde zorlanıyorum, barınma desteği talep ediyorum.",
                Status = ApplicationStatus.UnderReview,
                AssignedPersonnelId = personnelId,
                CreatedDate = DateTime.UtcNow.AddHours(-2),
                UpdatedDate = DateTime.UtcNow.AddHours(-1)
            }
        };

        await context.Citizens.AddRangeAsync(citizens);
        await context.Users.AddRangeAsync(users);
        await context.Applications.AddRangeAsync(applications);
        await context.SaveChangesAsync();

        logger.LogInformation("Seed data başarıyla yüklendi.");
    }
}
