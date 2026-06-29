using BasvuruYonetimSistemi.Domain.Common;
using BasvuruYonetimSistemi.Domain.Enums;

namespace BasvuruYonetimSistemi.Domain.Entities;

public class SupportApplication : BaseEntity, ISoftDeletable
{
    public string ApplicationNumber { get; set; } = string.Empty;
    public Guid CitizenId { get; set; }
    public SupportType SupportType { get; set; }
    public string Description { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public Guid? AssignedPersonnelId { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedDate { get; set; }

    public Citizen Citizen { get; set; } = null!;
    public User? AssignedPersonnel { get; set; }
    public ICollection<ApplicationNote> Notes { get; set; } = new List<ApplicationNote>();
}
