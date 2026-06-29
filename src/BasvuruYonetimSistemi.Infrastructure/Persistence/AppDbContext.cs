using BasvuruYonetimSistemi.Domain.Common;
using BasvuruYonetimSistemi.Domain.Entities;
using BasvuruYonetimSistemi.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BasvuruYonetimSistemi.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Citizen> Citizens => Set<Citizen>();
    public DbSet<SupportApplication> Applications => Set<SupportApplication>();
    public DbSet<ApplicationNote> ApplicationNotes => Set<ApplicationNote>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        ApplySoftDeleteFilters(modelBuilder);
    }

    private static void ApplySoftDeleteFilters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Citizen>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<SupportApplication>().HasQueryFilter(e => !e.IsDeleted);
    }
}
