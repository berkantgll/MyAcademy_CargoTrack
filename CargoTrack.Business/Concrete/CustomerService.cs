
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
    private readonly IRepository<AuditLog> _auditRepository;
    private readonly ICurrentUserContext _currentUser;
    private readonly IValidator<CustomerDto> _validator;

    public CustomerService(
        IRepository<Customer> repository,
        IRepository<AuditLog> auditRepository,
        ICurrentUserContext currentUser,
        IValidator<CustomerDto> validator)
    {
        _repository = repository;
        _auditRepository = auditRepository;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<List<CustomerDto>> GetAllAsync()
    {
        var customers = await _repository.GetAllAsync();

        return customers.Adapt<List<CustomerDto>>();
    }

    public async Task<CustomerDto?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        var customer = await _repository.GetByIdAsync(id);

        return customer?.Adapt<CustomerDto>();
    }

    public async Task<Guid> SaveAsync(CustomerDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        // FluentValidation
        var validation = await _validator.ValidateAsync(dto);

        if (!validation.IsValid)
        {
            throw new ArgumentException(
                string.Join(" ",
                    validation.Errors.Select(x => x.ErrorMessage)));
        }

        bool isNew = dto.Id == Guid.Empty;

        Customer customer;
        string description;

        if (isNew)
        {
            customer = new Customer
            {
                CreatedDate = DateTime.UtcNow
            };

            _repository.Add(customer);

            description = "Yeni müşteri kaydı oluşturuldu.";
        }
        else
        {
            customer = await _repository.GetByIdAsync(dto.Id)
                ?? throw new InvalidOperationException(
                    "Müşteri bulunamadı.");

            // Audit Log içerisinde kişisel bilgileri saklamıyoruz.
            // Yalnızca değişen alanların adlarını kaydediyoruz.
            var changedFields = new List<string>();

            if (customer.FirstName != dto.FirstName.Trim())
                changedFields.Add(nameof(Customer.FirstName));

            if (customer.LastName != dto.LastName.Trim())
                changedFields.Add(nameof(Customer.LastName));

            if (customer.PhoneNumber != dto.PhoneNumber.Trim())
                changedFields.Add(nameof(Customer.PhoneNumber));

            var newEmail = string.IsNullOrWhiteSpace(dto.Email)
                ? null
                : dto.Email.Trim();

            if (customer.Email != newEmail)
                changedFields.Add(nameof(Customer.Email));

            description = changedFields.Count == 0
                ? "Müşteri kaydı değişiklik olmadan kaydedildi."
                : "Müşteri alanları güncellendi: " +
                  string.Join(", ", changedFields);

            customer.UpdatedDate = DateTime.UtcNow;
        }

        customer.FirstName = dto.FirstName.Trim();
        customer.LastName = dto.LastName.Trim();
        customer.PhoneNumber = dto.PhoneNumber.Trim();

        customer.Email = string.IsNullOrWhiteSpace(dto.Email)
            ? null
            : dto.Email.Trim();

        AddAudit(
            customer,
            isNew ? "Create" : "Update",
            description);

        // Müşteri ve AuditLog aynı DbContext üzerinden kaydedilir.
        await _repository.SaveChangesAsync();

        return customer.Id;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        var customer = await _repository.GetByIdAsync(id);

        if (customer == null)
            return false;

        customer.UpdatedDate = DateTime.UtcNow;

        // Mevcut GenericRepository soft delete davranışı
        _repository.Delete(customer);

        AddAudit(
            customer,
            "Delete",
            "Müşteri kaydı soft delete ile silindi.");

        await _repository.SaveChangesAsync();

        return true;
    }

    private void AddAudit(
        Customer customer,
        string actionType,
        string description)
    {
        var now = DateTime.UtcNow;

        var audit = new AuditLog
        {
            CreatedDate = now,
            ActionDate = now,

            EntityName = nameof(Customer),
            EntityId = customer.Id,

            ActionType = actionType,
            PerformedBy = _currentUser.UserName,

            Description = description,

            // Telefon, e-posta ve ad-soyad gibi
            // kişisel bilgiler audit kaydına yazılmaz.
            OldValues = null,
            NewValues = null
        };

        _auditRepository.Add(audit);
    }
}
