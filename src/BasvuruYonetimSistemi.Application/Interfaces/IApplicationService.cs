using BasvuruYonetimSistemi.Application.Common;
using BasvuruYonetimSistemi.Application.DTOs.Applications;
using BasvuruYonetimSistemi.Domain.Enums;

namespace BasvuruYonetimSistemi.Application.Interfaces;

public interface IApplicationService
{
    Task<PagedResult<ApplicationListDto>> GetAllAsync(PaginationQuery query, Guid currentUserId, UserRole currentUserRole, Guid? citizenId, CancellationToken cancellationToken = default);
    Task<ApplicationDetailDto> GetByIdAsync(Guid id, Guid currentUserId, UserRole currentUserRole, Guid? citizenId, CancellationToken cancellationToken = default);
    Task<ApplicationDetailDto> CreateAsync(CreateApplicationDto dto, Guid currentUserId, UserRole currentUserRole, Guid? citizenId, CancellationToken cancellationToken = default);
    Task<ApplicationDetailDto> CreateOwnAsync(CreateOwnApplicationDto dto, Guid currentUserId, Guid citizenId, CancellationToken cancellationToken = default);
    Task<ApplicationDetailDto> UpdateAsync(Guid id, UpdateApplicationDto dto, Guid currentUserId, UserRole currentUserRole, Guid? citizenId, CancellationToken cancellationToken = default);
    Task<ApplicationDetailDto> UpdateStatusAsync(Guid id, UpdateApplicationStatusDto dto, Guid currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, Guid currentUserId, UserRole currentUserRole, Guid? citizenId, CancellationToken cancellationToken = default);
    Task<ApplicationNoteDto> AddNoteAsync(Guid applicationId, CreateApplicationNoteDto dto, Guid currentUserId, UserRole currentUserRole, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApplicationNoteDto>> GetNotesAsync(Guid applicationId, Guid currentUserId, UserRole currentUserRole, Guid? citizenId, CancellationToken cancellationToken = default);
}
