using CargoTrack.DTO.CargoDtos;
using CargoTrack.Entity.Enums;

namespace CargoTrack.Business.Abstract;

public interface ICargoService
{
    Task<bool> ExistsCargoAsync(Guid cargoId);
    Task<CargoDetailDto?> GetCargoAsync(Guid cargoId);
    Task<List<CargoListDto>> GetAllCargoAsync();
    Task<Guid> CreateCargoAsync(CreateCargoDto dto);
    Task<bool> UpdateCargoAsync(UpdateCargoDto dto);
    Task<bool> DeleteCargoAsync(Guid cargoId);
    Task<bool> ChangeCargoStatusAsync(ChangeCargoStatusDto dto);
    Task<CargoTrackingDto?> TrackCargoAsync(string trackingNumber);
    Task<List<CargoListDto>> GetByCustomerIdAsync(Guid customerId);
    Task<List<CargoListDto>> GetByBranchIdAsync(Guid branchId);
    Task<CargoAdminDetailDto?> GetAdminCargoDetailsAsync(Guid cargoId);
    Task<UpdateCargoDto?> GetCargoForEditAsync(Guid cargoId);
    Task<CargoAdminDetailDto?> GetManagerCargoAsync(
    Guid branchId, Guid cargoId);
    Task<bool> ChangeCargoStatusForBranchAsync(
        Guid branchId, ChangeCargoStatusDto dto);
    Task<(List<CargoListDto> Items, int TotalCount)> SearchCargosAsync(
    string? search,
    CargoStatus? status,
    Guid? branchId,
    int page,
    int pageSize);
    Task<UserCargoDetailDto?> GetUserCargoDetailsAsync(
    Guid customerId,
    Guid cargoId);

    Task<(List<CargoListDto> Items, int TotalCount)> GetCustomerPageAsync(
        Guid customerId, int page, int pageSize);

    Task<(List<CargoListDto> Items, int TotalCount)> GetBranchPageAsync(
        Guid branchId, int page, int pageSize);


    Task<(List<CargoListDto> Items, int TotalCount)>
        SearchCustomerPageAsync(
            Guid customerId,
            string? search,
            string? category,
            int page,
            int pageSize);

    Task<(int Total, int Active, int Delivered, int Returned)>
        GetCustomerStatsAsync(Guid customerId);

    Task<(List<CargoListDto> Items, int TotalCount)> SearchBranchPageAsync(
        Guid branchId,
        string? search,
        int? status,
        string? type,
        int page,
        int pageSize);

    Task<(int Total, int Active, int Delivered, int Problems)>
        GetBranchStatsAsync(Guid branchId);

}