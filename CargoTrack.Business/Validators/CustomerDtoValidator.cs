
using CargoTrack.DTO.CustomerDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators;

public class CustomerDtoValidator : AbstractValidator<CustomerDto>
{
    public CustomerDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("Müşteri adı zorunludur.")
            .MaximumLength(80)
            .WithMessage("Müşteri adı en fazla 80 karakter olabilir.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Müşteri soyadı zorunludur.")
            .MaximumLength(80)
            .WithMessage("Müşteri soyadı en fazla 80 karakter olabilir.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Telefon numarası zorunludur.")
            .MaximumLength(30)
            .WithMessage("Telefon numarası en fazla 30 karakter olabilir.");

        RuleFor(x => x.Email)
            .MaximumLength(254)
            .WithMessage("E-posta en fazla 254 karakter olabilir.")
            .EmailAddress()
            .WithMessage("Geçerli bir e-posta adresi giriniz.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}
