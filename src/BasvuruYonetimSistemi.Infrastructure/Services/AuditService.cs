using BasvuruYonetimSistemi.Application.Interfaces;
using BasvuruYonetimSistemi.Domain.Entities;
using BasvuruYonetimSistemi.Infrastructure.Persistence;

namespace BasvuruYonetimSistemi.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly AppDbContext _context;

    public AuditService(AppDbContext context) => _context = context;

    public async Task LogAsync(Guid userId, string action, string entityName, Guid entityId, CancellationToken cancellationToken = default)
    {
        var auditLog = new AuditLog
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            CreatedDate = DateTime.UtcNow
        };

        await _context.AuditLogs.AddAsync(auditLog, cancellationToken);
    }
}
