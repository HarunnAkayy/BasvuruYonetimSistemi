namespace BasvuruYonetimSistemi.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(Guid userId, string action, string entityName, Guid entityId, CancellationToken cancellationToken = default);
}
