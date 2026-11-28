
using CargoTrack.Business.Abstract;
using CargoTrack.DataAccess.Repositories.Abstract;
using CargoTrack.DTO.CargoPriceDtos;
using CargoTrack.Entity.Entities;
using FluentValidation;
using Mapster;
using System.Text.Json;

namespace CargoTrack.Business.Concrete;

public class CargoPriceService : ICargoPriceService
{
    private readonly IRepository<CargoPrice> _repository;
    private readonly IRepository<AuditLog> _auditRepository;
    private readonly ICurrentUserContext _currentUser;
    private readonly IValidator<CargoPriceDto> _validator;

    public CargoPriceService(
        IRepository<CargoPrice> repository,
        IRepository<AuditLog> auditRepository,
        ICurrentUserContext currentUser,
        IValidator<CargoPriceDto> validator)
    {
        _repository = repository;
        _auditRepository = auditRepository;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<List<CargoPriceDto>> GetAllAsync()
    {
        var prices = await _repository.GetAllAsync();
        return prices.Adapt<List<CargoPriceDto>>();
    }

    public async Task<CargoPriceDto?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        var price = await _repository.GetByIdAsync(id);
        return price?.Adapt<CargoPriceDto>();
    }

    public async Task<Guid> SaveAsync(CargoPriceDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var validation = await _validator.ValidateAsync(dto);

        if (!validation.IsValid)
        {
            throw new ArgumentException(
                string.Join(" ",
                    validation.Errors.Select(x => x.ErrorMessage)));
        }

        string origin = dto.OriginCity.Trim();
        string destination = dto.DestinationCity.Trim();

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

        bool isNew = dto.Id == Guid.Empty;

        CargoPrice price;
        string? oldValues = null;

        if (isNew)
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

            oldValues = Snapshot(price);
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

        AddAudit(
            price,
            isNew ? "Create" : "Update",
            oldValues);

        await _repository.SaveChangesAsync();

        return price.Id;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        var price = await _repository.GetByIdAsync(id);

        if (price == null)
            return false;

        string oldValues = Snapshot(price);

        price.UpdatedDate = DateTime.UtcNow;
        _repository.Delete(price);

        AddAudit(price, "Delete", oldValues);

        await _repository.SaveChangesAsync();

        return true;
    }

    private static string Snapshot(CargoPrice price)
    {
        return JsonSerializer.Serialize(new
        {
            price.OriginCity,
            price.DestinationCity,
            Type = price.Type.ToString(),
            price.BasePrice,
            price.PricePerUnit,
            price.SpecialPackagingFee,
            price.GiftWrappingFee,
            price.InsuranceFee,
            price.IsActive,
            price.IsDeleted
        });
    }

    private void AddAudit(
        CargoPrice price,
        string actionType,
        string? oldValues)
    {
        var now = DateTime.UtcNow;

        _auditRepository.Add(new AuditLog
        {
            CreatedDate = now,
            ActionDate = now,
            EntityName = nameof(CargoPrice),
            EntityId = price.Id,
            ActionType = actionType,
            PerformedBy = _currentUser.UserName,
            Description =
                $"Fiyat tarifesi için {actionType} işlemi.",
            OldValues = oldValues,
            NewValues = Snapshot(price)
        });
    }
}
