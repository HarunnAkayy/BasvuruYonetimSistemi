using BasvuruYonetimSistemi.Domain.Common;

namespace BasvuruYonetimSistemi.Domain.Entities;

public class AuditLog : BaseEntity
{
    public Guid UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public DateTime CreatedDate { get; set; }

    public User User { get; set; } = null!;
}
