
using CargoTrack.Business.Abstract;
using CargoTrack.DataAccess.Repositories.Abstract;
using CargoTrack.DTO.AddressDtos;
using CargoTrack.Entity.Entities;
using FluentValidation;
using Mapster;

namespace CargoTrack.Business.Concrete;

public class AddressService : IAddressService
{
    private readonly IRepository<Address> _repository;
    private readonly IRepository<Cargo> _cargoRepository;
    private readonly IRepository<AuditLog> _auditRepository;
    private readonly ICurrentUserContext _currentUser;
    private readonly IValidator<AddressDto> _validator;

    public AddressService(
        IRepository<Address> repository,
        IRepository<Cargo> cargoRepository,
        IRepository<AuditLog> auditRepository,
        ICurrentUserContext currentUser,
        IValidator<AddressDto> validator)
    {
        _repository = repository;
        _cargoRepository = cargoRepository;
        _auditRepository = auditRepository;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<List<AddressDto>> GetAllAsync()
    {
        var addresses = await _repository.GetAllAsync();
        return addresses.Adapt<List<AddressDto>>();
    }

    public async Task<AddressDto?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        var address = await _repository.GetByIdAsync(id);
        return address?.Adapt<AddressDto>();
    }

    public async Task<Guid> SaveAsync(AddressDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var validation = await _validator.ValidateAsync(dto);

        if (!validation.IsValid)
        {
            throw new ArgumentException(
                string.Join(" ",
                    validation.Errors.Select(x => x.ErrorMessage)));
        }

        bool isNew = dto.Id == Guid.Empty;

        Address address;

        if (isNew)
        {
            address = new Address
            {
                CreatedDate = DateTime.UtcNow
            };

            _repository.Add(address);
        }
        else
        {
            address = await _repository.GetByIdAsync(dto.Id)
                ?? throw new InvalidOperationException(
                    "Adres bulunamadı.");

            address.UpdatedDate = DateTime.UtcNow;
        }

        address.Country = dto.Country.Trim();
        address.City = dto.City.Trim();
        address.District = dto.District.Trim();
        address.Neighborhood = dto.Neighborhood.Trim();
        address.FullAddress = dto.FullAddress.Trim();

        address.AddressDescription =
            string.IsNullOrWhiteSpace(dto.AddressDescription)
                ? null
                : dto.AddressDescription.Trim();

        AddAudit(
            address,
            isNew ? "Create" : "Update");

        await _repository.SaveChangesAsync();

        return address.Id;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        var address = await _repository.GetByIdAsync(id);

        if (address == null)
            return false;

        // Kargo geçmişinde kullanılan adres silinemez.
        var cargos = await _cargoRepository.GetAllAsync();

        if (cargos.Any(x => x.DeliveryAddressId == id))
            return false;

        address.UpdatedDate = DateTime.UtcNow;

        _repository.Delete(address);

        AddAudit(address, "Delete");

        await _repository.SaveChangesAsync();

        return true;
    }

    private void AddAudit(Address address, string actionType)
    {
        var now = DateTime.UtcNow;

        _auditRepository.Add(new AuditLog
        {
            CreatedDate = now,
            ActionDate = now,
            EntityName = nameof(Address),
            EntityId = address.Id,
            ActionType = actionType,
            PerformedBy = _currentUser.UserName,
            Description =
                $"Adres kaydı için {actionType} işlemi.",

            // Açık adres bilgileri geçmiş tablosunda
            // ikinci kez saklanmaz.
            OldValues = null,
            NewValues = null
        });
    }
}
