
using CargoTrack.DTO.AddressDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators;

public class AddressDtoValidator : AbstractValidator<AddressDto>
{
    public AddressDtoValidator()
    {
        RuleFor(x => x.Country)
            .NotEmpty()
            .WithMessage("Ülke zorunludur.")
            .MaximumLength(100)
            .WithMessage("Ülke en fazla 100 karakter olabilir.");

        RuleFor(x => x.City)
            .NotEmpty()
            .WithMessage("Şehir zorunludur.")
            .MaximumLength(100)
            .WithMessage("Şehir en fazla 100 karakter olabilir.");

        RuleFor(x => x.District)
            .NotEmpty()
            .WithMessage("İlçe zorunludur.")
            .MaximumLength(100)
            .WithMessage("İlçe en fazla 100 karakter olabilir.");

        RuleFor(x => x.Neighborhood)
            .NotEmpty()
            .WithMessage("Mahalle zorunludur.")
            .MaximumLength(150)
            .WithMessage("Mahalle en fazla 150 karakter olabilir.");

        RuleFor(x => x.FullAddress)
            .NotEmpty()
            .WithMessage("Açık adres zorunludur.")
            .MaximumLength(500)
            .WithMessage("Açık adres en fazla 500 karakter olabilir.");

        RuleFor(x => x.AddressDescription)
            .MaximumLength(250)
            .WithMessage("Adres açıklaması en fazla 250 karakter olabilir.")
            .When(x => !string.IsNullOrWhiteSpace(x.AddressDescription));
    }
}
