using BasvuruYonetimSistemi.Application.Interfaces;
using BasvuruYonetimSistemi.Domain.Entities;
using BasvuruYonetimSistemi.Domain.Enums;
using BasvuruYonetimSistemi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BasvuruYonetimSistemi.Infrastructure.Repositories;

public class SupportApplicationRepository : Repository<SupportApplication>, ISupportApplicationRepository
{
    public SupportApplicationRepository(AppDbContext context) : base(context) { }

    public async Task<SupportApplication?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await Query()
            .Include(a => a.Citizen)
            .Include(a => a.AssignedPersonnel)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public async Task<bool> HasDuplicateApplicationTodayAsync(Guid citizenId, SupportType supportType, CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        return await Query()
            .AnyAsync(a =>
                a.CitizenId == citizenId &&
                a.SupportType == supportType &&
                a.CreatedDate >= today &&
                a.CreatedDate < tomorrow,
                cancellationToken);
    }

    public async Task<string> GenerateApplicationNumberAsync(CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow;
        var prefix = $"BYS-{today:yyyyMMdd}";

        var lastNumber = await Query()
            .Where(a => a.ApplicationNumber.StartsWith(prefix))
            .OrderByDescending(a => a.ApplicationNumber)
            .Select(a => a.ApplicationNumber)
            .FirstOrDefaultAsync(cancellationToken);

        var sequence = 1;
        if (!string.IsNullOrEmpty(lastNumber))
        {
            var parts = lastNumber.Split('-');
            if (parts.Length == 3 && int.TryParse(parts[2], out var lastSeq))
                sequence = lastSeq + 1;
        }

        return $"{prefix}-{sequence:D4}";
    }
}
