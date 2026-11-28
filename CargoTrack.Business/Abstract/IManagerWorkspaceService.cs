
using CargoTrack.DTO.DashboardDtos;

namespace CargoTrack.Business.Abstract;

public interface IManagerWorkspaceService
{
    Task<ManagerWorkspaceDto> GetAsync(
        Guid branchId,
        string page);
}
