
using CargoTrack.Business.Abstract;
using CargoTrack.DataAccess.Repositories.Abstract;
using CargoTrack.DTO.CargoPriceDtos;
using CargoTrack.Entity.Entities;
using FluentValidation;
using Mapster;

namespace CargoTrack.Business.Concrete;

public class CargoPriceService : ICargoPriceService
{
    private readonly IRepository<CargoPrice> _repository;
    private readonly IValidator<CargoPriceDto> _validator;

    public CargoPriceService(
        IRepository<CargoPrice> repository,
        IValidator<CargoPriceDto> validator)
    {
        _repository = repository;
        _validator = validator;
    }

    // Tüm fiyat tarifelerini getir
    public async Task<List<CargoPriceDto>> GetAllAsync()
    {
        var prices = await _repository.GetAllAsync();

        return prices.Adapt<List<CargoPriceDto>>();
    }

    // ID ile tarife getir
    public async Task<CargoPriceDto?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        var price = await _repository.GetByIdAsync(id);

        return price?.Adapt<CargoPriceDto>();
    }

    // Fiyat tarifesi oluştur veya güncelle
    public async Task<Guid> SaveAsync(CargoPriceDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        // DTO kuralları
        var result = await _validator.ValidateAsync(dto);

        if (!result.IsValid)
        {
            throw new ArgumentException(
                string.Join(" ",
                    result.Errors.Select(x => x.ErrorMessage)));
        }

        string origin = dto.OriginCity.Trim();
        string destination = dto.DestinationCity.Trim();

        // İş kuralı: Aynı güzergâh + gönderi tipi
        // için birden fazla tarife oluşturulamaz.
        var prices = await _repository.GetAllAsync();

        bool duplicate = prices.Any(x =>
            x.Id != dto.Id &&
            x.Type == dto.Type &&
            string.Equals(
                x.OriginCity,
                origin,
                StringComparison.OrdinalIgnoreCase) &&
            string.Equals(
                x.DestinationCity,
                destination,
                StringComparison.OrdinalIgnoreCase));

        if (duplicate)
        {
            throw new InvalidOperationException(
                "Bu güzergâh ve gönderi tipi için " +
                "fiyat tarifesi zaten mevcut.");
        }

        CargoPrice price;

        if (dto.Id == Guid.Empty)
        {
            price = new CargoPrice
            {
                CreatedDate = DateTime.UtcNow
            };

            _repository.Add(price);
        }
        else
        {
            price = await _repository.GetByIdAsync(dto.Id)
                ?? throw new InvalidOperationException(
                    "Fiyat tarifesi bulunamadı.");

            price.UpdatedDate = DateTime.UtcNow;
        }

        price.OriginCity = origin;
        price.DestinationCity = destination;
        price.Type = dto.Type;

        price.BasePrice = dto.BasePrice;
        price.PricePerUnit = dto.PricePerUnit;

        price.SpecialPackagingFee = dto.SpecialPackagingFee;
        price.GiftWrappingFee = dto.GiftWrappingFee;
        price.InsuranceFee = dto.InsuranceFee;

        price.IsActive = dto.IsActive;

        await _repository.SaveChangesAsync();

        return price.Id;
    }

    // Fiyat tarifesini soft delete ile sil
    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        var price = await _repository.GetByIdAsync(id);

        if (price == null)
            return false;

        price.UpdatedDate = DateTime.UtcNow;

        _repository.Delete(price);

        await _repository.SaveChangesAsync();

        return true;
    }
}
