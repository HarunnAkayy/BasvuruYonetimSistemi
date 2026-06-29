using BasvuruYonetimSistemi.Domain.Enums;

namespace BasvuruYonetimSistemi.Application.DTOs.Applications;

public class CreateApplicationDto
{
    public string? TcKimlikNo { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? PhoneNumber { get; set; }
    public SupportType SupportType { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class CreateOwnApplicationDto
{
    public SupportType SupportType { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class UpdateApplicationDto
{
    public string Description { get; set; } = string.Empty;
}

public class UpdateApplicationStatusDto
{
    public ApplicationStatus Status { get; set; }
    public Guid? AssignedPersonnelId { get; set; }
}

public class ApplicationListDto
{
    public Guid Id { get; set; }
    public string ApplicationNumber { get; set; } = string.Empty;
    public string CitizenFullName { get; set; } = string.Empty;
    public string TcKimlikNo { get; set; } = string.Empty;
    public SupportType SupportType { get; set; }
    public string SupportTypeName { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public string? AssignedPersonnelName { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}

public class ApplicationDetailDto : ApplicationListDto
{
    public string Description { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public Guid CitizenId { get; set; }
    public Guid? AssignedPersonnelId { get; set; }
}

public class CreateApplicationNoteDto
{
    public string Note { get; set; } = string.Empty;
}

public class ApplicationNoteDto
{
    public Guid Id { get; set; }
    public string Note { get; set; } = string.Empty;
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}
