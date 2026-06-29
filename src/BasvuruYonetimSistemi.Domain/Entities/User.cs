using BasvuruYonetimSistemi.Domain.Common;
using BasvuruYonetimSistemi.Domain.Enums;

namespace BasvuruYonetimSistemi.Domain.Entities;

public class User : BaseEntity, ISoftDeletable
{
    public string UserName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; }
    public Guid? CitizenId { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedDate { get; set; }

    public Citizen? Citizen { get; set; }
    public ICollection<SupportApplication> AssignedApplications { get; set; } = new List<SupportApplication>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
