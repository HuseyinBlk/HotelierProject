using FluentValidation;
using HotelierProject.DTO.Concrete.AppUserDtos;

namespace HotelierProject.Business.Validators.AppUserValidators;

public class LoginUserValidator : AbstractValidator<LoginUserDto>
{
    public LoginUserValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Kullanıcı adı veya e-posta boş bırakılamaz.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Şifre boş bırakılamaz.");
    }
}