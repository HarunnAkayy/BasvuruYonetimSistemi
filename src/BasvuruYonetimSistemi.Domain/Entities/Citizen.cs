using BasvuruYonetimSistemi.Domain.Common;

namespace BasvuruYonetimSistemi.Domain.Entities;

public class Citizen : BaseEntity, ISoftDeletable
{
    public string TcKimlikNo { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
    public DateTime? DeletedDate { get; set; }

    public User? User { get; set; }
    public ICollection<SupportApplication> Applications { get; set; } = new List<SupportApplication>();
}
