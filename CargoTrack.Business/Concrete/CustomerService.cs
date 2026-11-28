
using CargoTrack.Business.Abstract;
using CargoTrack.DataAccess.Repositories.Abstract;
using CargoTrack.DTO.CustomerDtos;
using CargoTrack.Entity.Entities;
using FluentValidation;
using Mapster;

namespace CargoTrack.Business.Concrete;

public class CustomerService : ICustomerService
{
    private readonly IRepository<Customer> _repository;
    private readonly IValidator<CustomerDto> _validator;

    public CustomerService(
        IRepository<Customer> repository,
        IValidator<CustomerDto> validator)
    {
        _repository = repository;
        _validator = validator;
    }

    // Bütün müşterileri getir
    public async Task<List<CustomerDto>> GetAllAsync()
    {
        var customers = await _repository.GetAllAsync();

        return customers.Adapt<List<CustomerDto>>();
    }

    // ID ile müşteri bul
    public async Task<CustomerDto?> GetByIdAsync(Guid id)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer == null)
            return null;

        return customer.Adapt<CustomerDto>();
    }

    // Müşteri oluştur veya güncelle
    public async Task<Guid> SaveAsync(CustomerDto dto)
    {
        // DTO doğrulaması
        var validationResult = await _validator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            throw new ArgumentException(
                string.Join(" ",
                    validationResult.Errors
                        .Select(x => x.ErrorMessage)));
        }

        Customer customer;

        if (dto.Id == Guid.Empty)
        {
            // Yeni müşteri
            customer = new Customer
            {
                CreatedDate = DateTime.UtcNow
            };

            _repository.Add(customer);
        }
        else
        {
            // Mevcut müşteriyi bul
            customer = await _repository.GetByIdAsync(dto.Id)
                ?? throw new InvalidOperationException(
                    "Müşteri bulunamadı.");

            customer.UpdatedDate = DateTime.UtcNow;
        }

        customer.FirstName = dto.FirstName.Trim();
        customer.LastName = dto.LastName.Trim();
        customer.PhoneNumber = dto.PhoneNumber.Trim();

        customer.Email = string.IsNullOrWhiteSpace(dto.Email)
            ? null
            : dto.Email.Trim();

        await _repository.SaveChangesAsync();

        return customer.Id;
    }

    // Müşteriyi soft delete ile sil
    public async Task<bool> DeleteAsync(Guid id)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer == null)
            return false;

        customer.UpdatedDate = DateTime.UtcNow;

        _repository.Delete(customer);

        await _repository.SaveChangesAsync();

        return true;
    }
}
