
using CargoTrack.DTO.EmployeeDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators;

public class EmployeeDtoValidator : AbstractValidator<EmployeeDto>
{
    public EmployeeDtoValidator()
    {
        RuleFor(x => x.EmployeeCode)
            .NotEmpty()
            .WithMessage("Personel kodu zorunludur.")
            .MaximumLength(30)
            .WithMessage("Personel kodu en fazla 30 karakter olabilir.");

        RuleFor(x => x.FullName)
            .NotEmpty()
            .WithMessage("Personel adı soyadı zorunludur.")
            .MaximumLength(150)
            .WithMessage("Personel adı en fazla 150 karakter olabilir.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Personel telefonu zorunludur.")
            .MaximumLength(30)
            .WithMessage("Telefon numarası en fazla 30 karakter olabilir.");

        RuleFor(x => x.BranchId)
            .NotEmpty()
            .WithMessage("Personelin bağlı olduğu şube seçilmelidir.");
    }
}
