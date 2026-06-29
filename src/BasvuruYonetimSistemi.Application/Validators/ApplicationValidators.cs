using BasvuruYonetimSistemi.Application.DTOs.Applications;
using BasvuruYonetimSistemi.Application.DTOs.Auth;
using FluentValidation;

namespace BasvuruYonetimSistemi.Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().WithMessage("Kullanıcı adı zorunludur.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Şifre zorunludur.");
    }
}

public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequestDto>
{
    public RefreshTokenRequestValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("Refresh token zorunludur.");
    }
}

public class CreateApplicationValidator : AbstractValidator<CreateApplicationDto>
{
    public CreateApplicationValidator()
    {
        RuleFor(x => x.TcKimlikNo)
            .NotEmpty().WithMessage("TC Kimlik No zorunludur.")
            .Length(11).WithMessage("TC Kimlik No 11 karakter olmalıdır.");

        RuleFor(x => x.FirstName).NotEmpty().WithMessage("Ad zorunludur.");
        RuleFor(x => x.LastName).NotEmpty().WithMessage("Soyad zorunludur.");
        RuleFor(x => x.BirthDate).NotEmpty().WithMessage("Doğum tarihi zorunludur.");
        RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Telefon numarası zorunludur.");
        RuleFor(x => x.SupportType).IsInEnum().WithMessage("Geçerli bir destek türü seçiniz.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Açıklama zorunludur.")
            .MinimumLength(10).WithMessage("Açıklama en az 10 karakter olmalıdır.")
            .MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir.");
    }
}

public class CreateOwnApplicationValidator : AbstractValidator<CreateOwnApplicationDto>
{
    public CreateOwnApplicationValidator()
    {
        RuleFor(x => x.SupportType).IsInEnum().WithMessage("Geçerli bir destek türü seçiniz.");
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Açıklama zorunludur.")
            .MinimumLength(10).WithMessage("Açıklama en az 10 karakter olmalıdır.")
            .MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir.");
    }
}

public class UpdateApplicationValidator : AbstractValidator<UpdateApplicationDto>
{
    public UpdateApplicationValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Açıklama zorunludur.")
            .MinimumLength(10).WithMessage("Açıklama en az 10 karakter olmalıdır.")
            .MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir.");
    }
}

public class UpdateApplicationStatusValidator : AbstractValidator<UpdateApplicationStatusDto>
{
    public UpdateApplicationStatusValidator()
    {
        RuleFor(x => x.Status).IsInEnum().WithMessage("Geçerli bir durum seçiniz.");
    }
}

public class CreateApplicationNoteValidator : AbstractValidator<CreateApplicationNoteDto>
{
    public CreateApplicationNoteValidator()
    {
        RuleFor(x => x.Note)
            .NotEmpty().WithMessage("Not zorunludur.")
            .MaximumLength(2000).WithMessage("Not en fazla 2000 karakter olabilir.");
    }
}
