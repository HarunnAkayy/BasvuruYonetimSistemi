using BasvuruYonetimSistemi.Domain.Entities;
using BasvuruYonetimSistemi.Domain.Enums;

namespace BasvuruYonetimSistemi.Application.Interfaces;

public interface ISupportApplicationRepository : IRepository<SupportApplication>
{
    Task<SupportApplication?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> HasDuplicateApplicationTodayAsync(Guid citizenId, SupportType supportType, CancellationToken cancellationToken = default);
    Task<string> GenerateApplicationNumberAsync(CancellationToken cancellationToken = default);
}
