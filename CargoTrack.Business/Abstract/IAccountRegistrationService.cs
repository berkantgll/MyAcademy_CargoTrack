
using CargoTrack.DTO.AuthDtos;
using CargoTrack.Entity.Entities;

namespace CargoTrack.Business.Abstract;

public interface IAccountRegistrationService
{
    Task<AccountRegistrationResult> RegisterAsync(RegisterDto dto);
}

public class AccountRegistrationResult
{
    public bool Succeeded { get; set; }

    public AppUser? User { get; set; }

    public List<string> Errors { get; set; } = new();
}
