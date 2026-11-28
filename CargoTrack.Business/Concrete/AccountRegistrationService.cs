
using CargoTrack.Business.Abstract;
using CargoTrack.DataAccess.Repositories.Abstract;
using CargoTrack.DTO.AuthDtos;
using CargoTrack.Entity.Entities;
using Microsoft.AspNetCore.Identity;

namespace CargoTrack.Business.Concrete;

public class AccountRegistrationService : IAccountRegistrationService
{
    private readonly ICustomerAccountRepository _customerRepository;
    private readonly IRepository<AuditLog> _auditRepository;
    private readonly UserManager<AppUser> _userManager;

    public AccountRegistrationService(
        ICustomerAccountRepository customerRepository,
        IRepository<AuditLog> auditRepository,
        UserManager<AppUser> userManager)
    {
        _customerRepository = customerRepository;
        _auditRepository = auditRepository;
        _userManager = userManager;
    }

    public async Task<AccountRegistrationResult> RegisterAsync(
        RegisterDto dto)
    {
        var result = new AccountRegistrationResult();

        if (dto == null)
        {
            result.Errors.Add("Kayıt bilgileri boş olamaz.");
            return result;
        }

        if (string.IsNullOrWhiteSpace(dto.FirstName) ||
            string.IsNullOrWhiteSpace(dto.LastName) ||
            string.IsNullOrWhiteSpace(dto.PhoneNumber) ||
            string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            result.Errors.Add(
                "Kayıt formundaki zorunlu alanları doldurun.");

            return result;
        }

        if (dto.Password != dto.ConfirmPassword)
        {
            result.Errors.Add("Şifreler eşleşmiyor.");
            return result;
        }

        string email = dto.Email.Trim();
        string phone = dto.PhoneNumber.Trim();

        var customer = new Customer
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            PhoneNumber = phone,
            Email = email,
            CreatedDate = DateTime.UtcNow
        };

        var user = new AppUser
        {
            UserName = email,
            Email = email,
            PhoneNumber = phone,
            CustomerId = customer.Id,
            Customer = customer
        };

        try
        {
            bool saved = await _customerRepository
                .ExecuteInTransactionAsync(async () =>
                {
                    var identityResult =
                        await _userManager.CreateAsync(
                            user,
                            dto.Password);

                    if (!identityResult.Succeeded)
                    {
                        result.Errors.AddRange(
                            identityResult.Errors
                                .Select(x => x.Description));

                        return false;
                    }

                    // Herkese açık kayıt yalnızca User rolü alır.
                    var roleResult =
                        await _userManager.AddToRoleAsync(
                            user,
                            "User");

                    if (!roleResult.Succeeded)
                    {
                        result.Errors.AddRange(
                            roleResult.Errors
                                .Select(x => x.Description));

                        return false;
                    }

                    var now = DateTime.UtcNow;

                    _auditRepository.Add(new AuditLog
                    {
                        CreatedDate = now,
                        ActionDate = now,
                        EntityName = nameof(AppUser),
                        EntityId = user.Id,
                        ActionType = "Create",
                        PerformedBy = user.Id.ToString(),
                        Description =
                            "Müşteri hesabı oluşturuldu.",
                        OldValues = null,
                        NewValues = null
                    });

                    // Audit kaydı, Identity işlemleriyle aynı
                    // transaction içerisinde kaydedilir.
                    await _customerRepository.SaveChangesAsync();

                    return true;
                });

            result.Succeeded = saved;

            if (saved)
            {
                result.User = user;
            }
            else if (result.Errors.Count == 0)
            {
                result.Errors.Add(
                    "Kullanıcı kaydı tamamlanamadı.");
            }

            return result;
        }
        catch (Exception)
        {
            result.Errors.Add(
                "Kullanıcı kaydı sırasında bir hata oluştu.");

            return result;
        }
    }
}
