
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
    private readonly IValidator<AddressDto> _validator;

    public AddressService(
        IRepository<Address> repository,
        IRepository<Cargo> cargoRepository,
        IValidator<AddressDto> validator)
    {
        _repository = repository;
        _cargoRepository = cargoRepository;
        _validator = validator;
    }

    // Tüm adresleri listele
    public async Task<List<AddressDto>> GetAllAsync()
    {
        var addresses = await _repository.GetAllAsync();

        return addresses.Adapt<List<AddressDto>>();
    }

    // ID ile adres getir
    public async Task<AddressDto?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        var address = await _repository.GetByIdAsync(id);

        return address?.Adapt<AddressDto>();
    }

    // Adres oluştur veya güncelle
    public async Task<Guid> SaveAsync(AddressDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        // FluentValidation
        var result = await _validator.ValidateAsync(dto);

        if (!result.IsValid)
        {
            throw new ArgumentException(
                string.Join(" ",
                    result.Errors.Select(x => x.ErrorMessage)));
        }

        Address address;

        if (dto.Id == Guid.Empty)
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

        await _repository.SaveChangesAsync();

        return address.Id;
    }

    // Soft Delete
    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        var address = await _repository.GetByIdAsync(id);

        if (address == null)
            return false;

        // Kargo geçmişinde kullanılan adres silinmesin.
        var cargos = await _cargoRepository.GetAllAsync();

        if (cargos.Any(x => x.DeliveryAddressId == id))
            return false;

        address.UpdatedDate = DateTime.UtcNow;

        _repository.Delete(address);

        await _repository.SaveChangesAsync();

        return true;
    }
}
