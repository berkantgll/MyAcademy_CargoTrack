
using CargoTrack.DTO.CargoPriceDtos;
using CargoTrack.Entity.Enums;
using FluentValidation;

namespace CargoTrack.Business.Validators;

public class CargoPriceDtoValidator : AbstractValidator<CargoPriceDto>
{
    public CargoPriceDtoValidator()
    {
        RuleFor(x => x.OriginCity)
            .NotEmpty()
            .WithMessage("Çıkış şehri zorunludur.")
            .MaximumLength(100)
            .WithMessage("Çıkış şehri en fazla 100 karakter olabilir.");

        RuleFor(x => x.DestinationCity)
            .NotEmpty()
            .WithMessage("Varış şehri zorunludur.")
            .MaximumLength(100)
            .WithMessage("Varış şehri en fazla 100 karakter olabilir.");

        RuleFor(x => x.Type)
            .IsInEnum()
            .WithMessage("Geçerli bir gönderi tipi seçilmelidir.");

        RuleFor(x => x.BasePrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Temel fiyat negatif olamaz.");

        RuleFor(x => x.PricePerUnit)
            .GreaterThan(0)
            .WithMessage("Birim fiyat sıfırdan büyük olmalıdır.");

        RuleFor(x => x.SpecialPackagingFee)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Özel paketleme ücreti negatif olamaz.");

        RuleFor(x => x.GiftWrappingFee)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Hediye paketi ücreti negatif olamaz.");

        RuleFor(x => x.InsuranceFee)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Sigorta ücreti negatif olamaz.");
    }
}
