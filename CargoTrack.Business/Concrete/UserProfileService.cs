
using CargoTrack.Business.Abstract;
using CargoTrack.DataAccess.Repositories.Abstract;
using CargoTrack.DTO.UserDtos;
using CargoTrack.Entity.Entities;
using Microsoft.AspNetCore.Identity;

namespace CargoTrack.Business.Concrete;

public class UserProfileService : IUserProfileService
{
    private readonly ICustomerAccountRepository _customerRepository;
    private readonly IRepository<AuditLog> _auditRepository;
    private readonly UserManager<AppUser> _userManager;

    public UserProfileService(
        ICustomerAccountRepository customerRepository,
        IRepository<AuditLog> auditRepository,
        UserManager<AppUser> userManager)
    {
        _customerRepository = customerRepository;
        _auditRepository = auditRepository;
        _userManager = userManager;
    }

    public async Task<UserProfileDto?> GetProfileAsync(
        Guid customerId,
        string email)
    {
        var customer = await _customerRepository
            .GetByIdAsync(customerId);

        if (customer == null)
            return null;

        return new UserProfileDto
        {
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            PhoneNumber = customer.PhoneNumber,
            Email = email
        };
    }

    public async Task<UserProfileUpdateResult> UpdateProfileAsync(
        Guid userId,
        Guid customerId,
        UserProfileDto dto)
    {
        var result = new UserProfileUpdateResult();

        if (dto == null)
        {
            result.Errors.Add("Profil bilgileri boş olamaz.");
            return result;
        }

        if (string.IsNullOrWhiteSpace(dto.FirstName) ||
            string.IsNullOrWhiteSpace(dto.LastName) ||
            string.IsNullOrWhiteSpace(dto.PhoneNumber))
        {
            result.Errors.Add(
                "Ad, soyad ve telefon zorunludur.");

            return result;
        }

        string firstName = dto.FirstName.Trim();
        string lastName = dto.LastName.Trim();
        string phone = dto.PhoneNumber.Trim();

        if (firstName.Length > 80 ||
            lastName.Length > 80 ||
            phone.Length > 30)
        {
            result.Errors.Add(
                "Girilen bilgiler izin verilen uzunluğu aşıyor.");

            return result;
        }

        if (userId == Guid.Empty ||
            customerId == Guid.Empty)
        {
            result.Errors.Add("Geçersiz kullanıcı bilgisi.");
            return result;
        }

        var user = await _userManager.FindByIdAsync(
            userId.ToString());

        if (user == null || user.CustomerId != customerId)
        {
            result.Errors.Add("Kullanıcı bulunamadı.");
            return result;
        }

        var customer = await _customerRepository
            .GetByIdAsync(customerId);

        if (customer == null)
        {
            result.Errors.Add("Müşteri kaydı bulunamadı.");
            return result;
        }

        try
        {
            bool saved = await _customerRepository
                .ExecuteInTransactionAsync(async () =>
                {
                    customer.FirstName = firstName;
                    customer.LastName = lastName;
                    customer.PhoneNumber = phone;
                    customer.UpdatedDate = DateTime.UtcNow;

                    user.PhoneNumber = phone;

                    var identityResult =
                        await _userManager.UpdateAsync(user);

                    if (!identityResult.Succeeded)
                    {
                        result.Errors.AddRange(
                            identityResult.Errors
                                .Select(x => x.Description));

                        return false;
                    }

                    var now = DateTime.UtcNow;

                    _auditRepository.Add(new AuditLog
                    {
                        CreatedDate = now,
                        ActionDate = now,
                        EntityName = nameof(Customer),
                        EntityId = customer.Id,
                        ActionType = "Update",
                        PerformedBy = user.Id.ToString(),
                        Description =
                            "Kullanıcı kendi profil bilgilerini güncelledi.",
                        OldValues = null,
                        NewValues = null
                    });

                    await _customerRepository.SaveChangesAsync();

                    return true;
                });

            result.Succeeded = saved;

            if (!saved && result.Errors.Count == 0)
            {
                result.Errors.Add(
                    "Profil güncellemesi tamamlanamadı.");
            }

            return result;
        }
        catch (Exception)
        {
            result.Errors.Add(
                "Profil güncellenirken bir hata oluştu.");

            return result;
        }
    }
}
