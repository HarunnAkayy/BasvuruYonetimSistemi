using BasvuruYonetimSistemi.Domain.Common;

namespace BasvuruYonetimSistemi.Domain.Entities;

public class ApplicationNote : BaseEntity
{
    public Guid ApplicationId { get; set; }
    public string Note { get; set; } = string.Empty;
    public Guid CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }

    public SupportApplication Application { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
}
