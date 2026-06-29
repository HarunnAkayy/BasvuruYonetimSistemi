using AutoMapper;
using BasvuruYonetimSistemi.Application.Common;
using BasvuruYonetimSistemi.Application.DTOs.Applications;
using BasvuruYonetimSistemi.Application.Exceptions;
using BasvuruYonetimSistemi.Application.Interfaces;
using BasvuruYonetimSistemi.Domain.Entities;
using BasvuruYonetimSistemi.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BasvuruYonetimSistemi.Application.Services;

public class ApplicationService : IApplicationService
{
    private readonly ISupportApplicationRepository _applicationRepository;
    private readonly IRepository<Citizen> _citizenRepository;
    private readonly IRepository<ApplicationNote> _noteRepository;
    private readonly IRepository<User> _userRepository;
    private readonly IAuditService _auditService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ApplicationService> _logger;

    public ApplicationService(
        ISupportApplicationRepository applicationRepository,
        IRepository<Citizen> citizenRepository,
        IRepository<ApplicationNote> noteRepository,
        IRepository<User> userRepository,
        IAuditService auditService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<ApplicationService> logger)
    {
        _applicationRepository = applicationRepository;
        _citizenRepository = citizenRepository;
        _noteRepository = noteRepository;
        _userRepository = userRepository;
        _auditService = auditService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<ApplicationListDto>> GetAllAsync(
        PaginationQuery query,
        Guid currentUserId,
        UserRole currentUserRole,
        Guid? citizenId,
        CancellationToken cancellationToken = default)
    {
        var applicationsQuery = _applicationRepository.Query()
            .AsNoTracking()
            .Include(a => a.Citizen)
            .Include(a => a.AssignedPersonnel)
            .AsQueryable();

        if (currentUserRole == UserRole.Citizen)
        {
            if (!citizenId.HasValue)
                throw new ForbiddenException("Vatandaş kaydınız bulunamadı.");

            applicationsQuery = applicationsQuery.Where(a => a.CitizenId == citizenId.Value);
        }

        if (query.Status.HasValue)
            applicationsQuery = applicationsQuery.Where(a => a.Status == query.Status.Value);

        if (query.SupportType.HasValue)
            applicationsQuery = applicationsQuery.Where(a => a.SupportType == query.SupportType.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            applicationsQuery = applicationsQuery.Where(a =>
                a.ApplicationNumber.ToLower().Contains(search) ||
                a.Citizen.TcKimlikNo.Contains(search) ||
                a.Citizen.FirstName.ToLower().Contains(search) ||
                a.Citizen.LastName.ToLower().Contains(search) ||
                a.Description.ToLower().Contains(search));
        }

        applicationsQuery = ApplySorting(applicationsQuery, query);

        var totalCount = await applicationsQuery.CountAsync(cancellationToken);

        var items = await applicationsQuery
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ApplicationListDto>
        {
            Items = _mapper.Map<List<ApplicationListDto>>(items),
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<ApplicationDetailDto> GetByIdAsync(
        Guid id,
        Guid currentUserId,
        UserRole currentUserRole,
        Guid? citizenId,
        CancellationToken cancellationToken = default)
    {
        var application = await _applicationRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Başvuru bulunamadı.");

        EnsureCitizenAccess(application, currentUserRole, citizenId);

        return _mapper.Map<ApplicationDetailDto>(application);
    }

    public async Task<ApplicationDetailDto> CreateAsync(
        CreateApplicationDto dto,
        Guid currentUserId,
        UserRole currentUserRole,
        Guid? citizenId,
        CancellationToken cancellationToken = default)
    {
        if (currentUserRole == UserRole.Citizen)
            throw new ForbiddenException("Vatandaşlar bu endpoint'i kullanamaz. Kendi başvuru endpoint'ini kullanın.");

        var existingCitizen = await _citizenRepository.Query()
            .FirstOrDefaultAsync(c => c.TcKimlikNo == dto.TcKimlikNo, cancellationToken);

        Citizen citizen;
        if (existingCitizen is null)
        {
            citizen = new Citizen
            {
                Id = Guid.NewGuid(),
                TcKimlikNo = dto.TcKimlikNo!,
                FirstName = dto.FirstName!,
                LastName = dto.LastName!,
                BirthDate = dto.BirthDate!.Value,
                PhoneNumber = dto.PhoneNumber!
            };
            await _citizenRepository.AddAsync(citizen, cancellationToken);
        }
        else
        {
            citizen = existingCitizen;
        }

        return await CreateApplicationInternalAsync(citizen, dto.SupportType, dto.Description, currentUserId, cancellationToken);
    }

    public async Task<ApplicationDetailDto> CreateOwnAsync(
        CreateOwnApplicationDto dto,
        Guid currentUserId,
        Guid citizenId,
        CancellationToken cancellationToken = default)
    {
        var citizen = await _citizenRepository.GetByIdAsync(citizenId, cancellationToken)
            ?? throw new NotFoundException("Vatandaş kaydı bulunamadı.");

        return await CreateApplicationInternalAsync(citizen, dto.SupportType, dto.Description, currentUserId, cancellationToken);
    }

    private async Task<ApplicationDetailDto> CreateApplicationInternalAsync(
        Citizen citizen,
        SupportType supportType,
        string description,
        Guid currentUserId,
        CancellationToken cancellationToken)
    {
        if (await _applicationRepository.HasDuplicateApplicationTodayAsync(citizen.Id, supportType, cancellationToken))
            throw new BusinessException("Aynı gün içerisinde aynı destek türü için ikinci başvuru yapılamaz.");

        var applicationNumber = await _applicationRepository.GenerateApplicationNumberAsync(cancellationToken);

        var application = new SupportApplication
        {
            Id = Guid.NewGuid(),
            ApplicationNumber = applicationNumber,
            CitizenId = citizen.Id,
            SupportType = supportType,
            Description = description,
            Status = ApplicationStatus.Pending,
            CreatedDate = DateTime.UtcNow
        };

        await _applicationRepository.AddAsync(application, cancellationToken);
        await _auditService.LogAsync(currentUserId, "Create", nameof(SupportApplication), application.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Başvuru oluşturuldu: {ApplicationNumber} - User: {UserId}", application.ApplicationNumber, currentUserId);

        var created = await _applicationRepository.GetByIdWithDetailsAsync(application.Id, cancellationToken);
        return _mapper.Map<ApplicationDetailDto>(created);
    }

    public async Task<ApplicationDetailDto> UpdateAsync(
        Guid id,
        UpdateApplicationDto dto,
        Guid currentUserId,
        UserRole currentUserRole,
        Guid? citizenId,
        CancellationToken cancellationToken = default)
    {
        var application = await _applicationRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Başvuru bulunamadı.");

        EnsureCitizenAccess(application, currentUserRole, citizenId);

        if (application.Status == ApplicationStatus.Approved)
            throw new BusinessException("Onaylanan başvuru düzenlenemez.");

        application.Description = dto.Description;
        application.UpdatedDate = DateTime.UtcNow;

        _applicationRepository.Update(application);
        await _auditService.LogAsync(currentUserId, "Update", nameof(SupportApplication), application.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ApplicationDetailDto>(application);
    }

    public async Task<ApplicationDetailDto> UpdateStatusAsync(
        Guid id,
        UpdateApplicationStatusDto dto,
        Guid currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        if (currentUserRole == UserRole.Citizen)
            throw new ForbiddenException("Durum güncelleme yetkiniz bulunmamaktadır.");

        var application = await _applicationRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Başvuru bulunamadı.");

        if (!ApplicationStatusTransition.CanTransition(application.Status, dto.Status))
            throw new BusinessException(ApplicationStatusTransition.GetTransitionErrorMessage(application.Status, dto.Status));

        if (dto.AssignedPersonnelId.HasValue)
        {
            var personnel = await _userRepository.GetByIdAsync(dto.AssignedPersonnelId.Value, cancellationToken)
                ?? throw new NotFoundException("Atanan personel bulunamadı.");

            if (personnel.Role is not (UserRole.Personnel or UserRole.Admin))
                throw new BusinessException("Yalnızca personel veya admin atanabilir.");
        }

        var oldStatus = application.Status;
        application.Status = dto.Status;
        application.AssignedPersonnelId = dto.AssignedPersonnelId ?? application.AssignedPersonnelId;

        if (currentUserRole is UserRole.Personnel or UserRole.Admin)
        {
            if (dto.Status is ApplicationStatus.UnderReview or ApplicationStatus.Approved or ApplicationStatus.Rejected)
                application.AssignedPersonnelId ??= currentUserId;
        }

        application.UpdatedDate = DateTime.UtcNow;

        _applicationRepository.Update(application);
        await _auditService.LogAsync(currentUserId, $"StatusChange:{oldStatus}->{dto.Status}", nameof(SupportApplication), application.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Başvuru durumu değiştirildi: {ApplicationNumber} {OldStatus} -> {NewStatus}",
            application.ApplicationNumber, oldStatus, dto.Status);

        return _mapper.Map<ApplicationDetailDto>(application);
    }

    public async Task DeleteAsync(
        Guid id,
        Guid currentUserId,
        UserRole currentUserRole,
        Guid? citizenId,
        CancellationToken cancellationToken = default)
    {
        if (currentUserRole == UserRole.Citizen)
            throw new ForbiddenException("Silme yetkiniz bulunmamaktadır.");

        var application = await _applicationRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Başvuru bulunamadı.");

        application.IsDeleted = true;
        application.DeletedDate = DateTime.UtcNow;
        application.UpdatedDate = DateTime.UtcNow;

        _applicationRepository.Update(application);
        await _auditService.LogAsync(currentUserId, "SoftDelete", nameof(SupportApplication), application.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Başvuru silindi (soft delete): {ApplicationNumber}", application.ApplicationNumber);
    }

    public async Task<ApplicationNoteDto> AddNoteAsync(
        Guid applicationId,
        CreateApplicationNoteDto dto,
        Guid currentUserId,
        UserRole currentUserRole,
        CancellationToken cancellationToken = default)
    {
        if (currentUserRole == UserRole.Citizen)
            throw new ForbiddenException("Not ekleme yetkiniz bulunmamaktadır.");

        var application = await _applicationRepository.GetByIdAsync(applicationId, cancellationToken)
            ?? throw new NotFoundException("Başvuru bulunamadı.");

        var note = new ApplicationNote
        {
            Id = Guid.NewGuid(),
            ApplicationId = applicationId,
            Note = dto.Note,
            CreatedBy = currentUserId,
            CreatedDate = DateTime.UtcNow
        };

        await _noteRepository.AddAsync(note, cancellationToken);
        await _auditService.LogAsync(currentUserId, "AddNote", nameof(ApplicationNote), note.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var createdNote = await _noteRepository.Query()
            .AsNoTracking()
            .Include(n => n.CreatedByUser)
            .FirstAsync(n => n.Id == note.Id, cancellationToken);

        return _mapper.Map<ApplicationNoteDto>(createdNote);
    }

    public async Task<IReadOnlyList<ApplicationNoteDto>> GetNotesAsync(
        Guid applicationId,
        Guid currentUserId,
        UserRole currentUserRole,
        Guid? citizenId,
        CancellationToken cancellationToken = default)
    {
        var application = await _applicationRepository.GetByIdAsync(applicationId, cancellationToken)
            ?? throw new NotFoundException("Başvuru bulunamadı.");

        EnsureCitizenAccess(application, currentUserRole, citizenId);

        var notes = await _noteRepository.Query()
            .AsNoTracking()
            .Include(n => n.CreatedByUser)
            .Where(n => n.ApplicationId == applicationId)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<ApplicationNoteDto>>(notes);
    }

    private static void EnsureCitizenAccess(SupportApplication application, UserRole role, Guid? citizenId)
    {
        if (role == UserRole.Citizen)
        {
            if (!citizenId.HasValue || application.CitizenId != citizenId.Value)
                throw new ForbiddenException("Bu başvuruya erişim yetkiniz bulunmamaktadır.");
        }
    }

    private static IQueryable<SupportApplication> ApplySorting(IQueryable<SupportApplication> query, PaginationQuery pagination)
    {
        return pagination.SortBy?.ToLower() switch
        {
            "applicationnumber" => pagination.SortDescending
                ? query.OrderByDescending(a => a.ApplicationNumber)
                : query.OrderBy(a => a.ApplicationNumber),
            "status" => pagination.SortDescending
                ? query.OrderByDescending(a => a.Status)
                : query.OrderBy(a => a.Status),
            "supporttype" => pagination.SortDescending
                ? query.OrderByDescending(a => a.SupportType)
                : query.OrderBy(a => a.SupportType),
            "updateddate" => pagination.SortDescending
                ? query.OrderByDescending(a => a.UpdatedDate)
                : query.OrderBy(a => a.UpdatedDate),
            _ => pagination.SortDescending
                ? query.OrderByDescending(a => a.CreatedDate)
                : query.OrderBy(a => a.CreatedDate)
        };
    }
}
