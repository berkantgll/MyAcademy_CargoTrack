
using CargoTrack.DTO.UserDtos;

namespace CargoTrack.Business.Abstract;

public interface IUserProfileService
{
    Task<UserProfileDto?> GetProfileAsync(Guid customerId, string email);

    Task<UserProfileUpdateResult> UpdateProfileAsync(
        Guid userId,
        Guid customerId,
        UserProfileDto dto);
}

public class UserProfileUpdateResult
{
    public bool Succeeded { get; set; }

    public List<string> Errors { get; set; } = new();
}
