using BasvuruYonetimSistemi.Application.DTOs.Applications;
using BasvuruYonetimSistemi.Domain.Entities;
using BasvuruYonetimSistemi.Domain.Enums;
using AutoMapper;

namespace BasvuruYonetimSistemi.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<SupportApplication, ApplicationListDto>()
            .ForMember(d => d.CitizenFullName, opt => opt.MapFrom(s => $"{s.Citizen.FirstName} {s.Citizen.LastName}"))
            .ForMember(d => d.TcKimlikNo, opt => opt.MapFrom(s => s.Citizen.TcKimlikNo))
            .ForMember(d => d.SupportTypeName, opt => opt.MapFrom(s => s.SupportType.ToString()))
            .ForMember(d => d.StatusName, opt => opt.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.AssignedPersonnelName, opt => opt.MapFrom(s => s.AssignedPersonnel != null ? s.AssignedPersonnel.FullName : null));

        CreateMap<SupportApplication, ApplicationDetailDto>()
            .IncludeBase<SupportApplication, ApplicationListDto>()
            .ForMember(d => d.PhoneNumber, opt => opt.MapFrom(s => s.Citizen.PhoneNumber))
            .ForMember(d => d.BirthDate, opt => opt.MapFrom(s => s.Citizen.BirthDate));

        CreateMap<ApplicationNote, ApplicationNoteDto>()
            .ForMember(d => d.CreatedByName, opt => opt.MapFrom(s => s.CreatedByUser.FullName));
    }
}
