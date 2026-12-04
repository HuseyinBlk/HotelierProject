using FluentValidation;
using HotelierProject.DTO.Concrete.AboutDtos;

namespace HotelierProject.Business.Validators.AboutValidators;

public class UpdateAboutValidator : AbstractValidator<UpdateAboutDto>
{
    public UpdateAboutValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Güncellenecek kayıt için geçerli bir ID girilmelidir.");

        RuleFor(x => x.Title1)
            .NotEmpty().WithMessage("Üst başlık boş bırakılamaz.")
            .MinimumLength(2).WithMessage("Üst başlık en az 2 karakter olmalıdır.")
            .MaximumLength(100).WithMessage("Üst başlık en fazla 100 karakter olabilir.");

        RuleFor(x => x.Title2)
            .NotEmpty().WithMessage("Vurgulu başlık boş bırakılamaz.")
            .MinimumLength(2).WithMessage("Vurgulu başlık en az 2 karakter olmalıdır.")
            .MaximumLength(100).WithMessage("Vurgulu başlık en fazla 100 karakter olabilir.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Hakkımızda açıklaması boş bırakılamaz.")
            .MinimumLength(20).WithMessage("Hakkımızda açıklaması en az 20 karakter olmalıdır.")
            .MaximumLength(1500).WithMessage("Hakkımızda açıklaması en fazla 1500 karakter olabilir.");

        RuleFor(x => x.RoomCount)
            .GreaterThanOrEqualTo(0).WithMessage("Oda sayısı 0'dan küçük olamaz.");

        RuleFor(x => x.StaffCount)
            .GreaterThanOrEqualTo(0).WithMessage("Personel sayısı 0'dan küçük olamaz.");

        RuleFor(x => x.ClientCount)
            .GreaterThanOrEqualTo(0).WithMessage("Misafir sayısı 0'dan küçük olamaz.");
    }
}