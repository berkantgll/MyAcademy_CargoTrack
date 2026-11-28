
using CargoTrack.DTO.BranchDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators;

public class BranchDtoValidator : AbstractValidator<BranchDto>
{
    public BranchDtoValidator()
    {
        RuleFor(x => x.BranchCode)
            .NotEmpty()
            .WithMessage("Şube kodu zorunludur.")
            .MaximumLength(30)
            .WithMessage("Şube kodu en fazla 30 karakter olabilir.");

        RuleFor(x => x.BranchName)
            .NotEmpty()
            .WithMessage("Şube adı zorunludur.")
            .MaximumLength(150)
            .WithMessage("Şube adı en fazla 150 karakter olabilir.");

        RuleFor(x => x.BranchCity)
            .NotEmpty()
            .WithMessage("Şehir zorunludur.")
            .MaximumLength(100)
            .WithMessage("Şehir en fazla 100 karakter olabilir.");

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(30)
            .WithMessage("Telefon numarası en fazla 30 karakter olabilir.");
    }
}
