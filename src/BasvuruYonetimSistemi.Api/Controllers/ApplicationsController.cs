using System.Text.Json;
using BasvuruYonetimSistemi.Api.Extensions;
using BasvuruYonetimSistemi.Application.Common;
using BasvuruYonetimSistemi.Application.DTOs.Applications;
using BasvuruYonetimSistemi.Application.Interfaces;
using BasvuruYonetimSistemi.Domain.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BasvuruYonetimSistemi.Api.Controllers;

[ApiController]
[Route("api/applications")]
[Authorize]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;
    private readonly IValidator<CreateApplicationDto> _createValidator;
    private readonly IValidator<CreateOwnApplicationDto> _createOwnValidator;
    private readonly IValidator<UpdateApplicationDto> _updateValidator;
    private readonly IValidator<UpdateApplicationStatusDto> _statusValidator;
    private readonly IValidator<CreateApplicationNoteDto> _noteValidator;

    public ApplicationsController(
        IApplicationService applicationService,
        IValidator<CreateApplicationDto> createValidator,
        IValidator<CreateOwnApplicationDto> createOwnValidator,
        IValidator<UpdateApplicationDto> updateValidator,
        IValidator<UpdateApplicationStatusDto> statusValidator,
        IValidator<CreateApplicationNoteDto> noteValidator)
    {
        _applicationService = applicationService;
        _createValidator = createValidator;
        _createOwnValidator = createOwnValidator;
        _updateValidator = updateValidator;
        _statusValidator = statusValidator;
        _noteValidator = noteValidator;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ApplicationListDto>>>> GetAll(
        [FromQuery] PaginationQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _applicationService.GetAllAsync(
            query,
            User.GetUserId(),
            User.GetUserRole(),
            User.GetCitizenId(),
            cancellationToken);

        return Ok(ApiResponse<PagedResult<ApplicationListDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ApplicationDetailDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _applicationService.GetByIdAsync(
            id,
            User.GetUserId(),
            User.GetUserRole(),
            User.GetCitizenId(),
            cancellationToken);

        return Ok(ApiResponse<ApplicationDetailDto>.Ok(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ApplicationDetailDto>>> Create(
        [FromBody] JsonElement body,
        CancellationToken cancellationToken)
    {
        if (User.GetUserRole() == UserRole.Citizen)
        {
            var ownDto = JsonSerializer.Deserialize<CreateOwnApplicationDto>(body.GetRawText(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
            await _createOwnValidator.ValidateAndThrowAsync(ownDto, cancellationToken);

            var citizenId = User.GetCitizenId()
                ?? throw new BasvuruYonetimSistemi.Application.Exceptions.ForbiddenException("Vatandaş kaydınız bulunamadı.");

            var ownResult = await _applicationService.CreateOwnAsync(
                ownDto, User.GetUserId(), citizenId, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = ownResult.Id },
                ApiResponse<ApplicationDetailDto>.Ok(ownResult, "Başvuru başarıyla oluşturuldu."));
        }

        var dto = JsonSerializer.Deserialize<CreateApplicationDto>(body.GetRawText(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        await _createValidator.ValidateAndThrowAsync(dto, cancellationToken);

        var result = await _applicationService.CreateAsync(
            dto,
            User.GetUserId(),
            User.GetUserRole(),
            User.GetCitizenId(),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = result.Id },
            ApiResponse<ApplicationDetailDto>.Ok(result, "Başvuru başarıyla oluşturuldu."));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ApplicationDetailDto>>> Update(
        Guid id,
        [FromBody] UpdateApplicationDto dto,
        CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(dto, cancellationToken);

        var result = await _applicationService.UpdateAsync(
            id,
            dto,
            User.GetUserId(),
            User.GetUserRole(),
            User.GetCitizenId(),
            cancellationToken);

        return Ok(ApiResponse<ApplicationDetailDto>.Ok(result, "Başvuru güncellendi."));
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Admin,Personnel")]
    public async Task<ActionResult<ApiResponse<ApplicationDetailDto>>> UpdateStatus(
        Guid id,
        [FromBody] UpdateApplicationStatusDto dto,
        CancellationToken cancellationToken)
    {
        await _statusValidator.ValidateAndThrowAsync(dto, cancellationToken);

        var result = await _applicationService.UpdateStatusAsync(
            id,
            dto,
            User.GetUserId(),
            User.GetUserRole(),
            cancellationToken);

        return Ok(ApiResponse<ApplicationDetailDto>.Ok(result, "Başvuru durumu güncellendi."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin,Personnel")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _applicationService.DeleteAsync(
            id,
            User.GetUserId(),
            User.GetUserRole(),
            User.GetCitizenId(),
            cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { }, "Başvuru silindi."));
    }

    [HttpPost("{id:guid}/notes")]
    [Authorize(Roles = "Admin,Personnel")]
    public async Task<ActionResult<ApiResponse<ApplicationNoteDto>>> AddNote(
        Guid id,
        [FromBody] CreateApplicationNoteDto dto,
        CancellationToken cancellationToken)
    {
        await _noteValidator.ValidateAndThrowAsync(dto, cancellationToken);

        var result = await _applicationService.AddNoteAsync(
            id,
            dto,
            User.GetUserId(),
            User.GetUserRole(),
            cancellationToken);

        return Ok(ApiResponse<ApplicationNoteDto>.Ok(result, "Not eklendi."));
    }

    [HttpGet("{id:guid}/notes")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ApplicationNoteDto>>>> GetNotes(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _applicationService.GetNotesAsync(
            id,
            User.GetUserId(),
            User.GetUserRole(),
            User.GetCitizenId(),
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<ApplicationNoteDto>>.Ok(result));
    }
}
