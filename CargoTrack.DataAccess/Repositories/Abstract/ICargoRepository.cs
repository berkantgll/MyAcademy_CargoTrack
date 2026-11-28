
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.Abstract;

public interface ICargoRepository : IRepository<Cargo>
{
    Task<List<Cargo>> GetAllWithDetailsAsync();

    Task<Cargo?> GetByIdWithDetailsAsync(Guid cargoId);

    Task<Cargo?> GetByTrackingNumberAsync(string trackingNumber);

    Task<List<Cargo>> GetByCustomerIdWithDetailsAsync(Guid customerId);

    Task<List<Cargo>> GetByBranchIdWithDetailsAsync(Guid branchId);

    Task<(List<Cargo> Items, int TotalCount)> GetCustomerPageAsync(
        Guid customerId, int page, int pageSize);

    Task<(List<Cargo> Items, int TotalCount)> GetBranchPageAsync(
        Guid branchId, int page, int pageSize);

    Task<(List<Cargo> Items, int TotalCount)>
        SearchCustomerPageAsync(
            Guid customerId,
            string? search,
            string? category,
            int page,
            int pageSize);

    Task<(int Total, int Active, int Delivered, int Returned)>
        GetCustomerStatsAsync(Guid customerId);

    Task<(List<Cargo> Items, int TotalCount)> SearchBranchPageAsync(
        Guid branchId,
        string? search,
        int? status,
        string? type,
        int page,
        int pageSize);

    Task<(int Total, int Active, int Delivered, int Problems)>
        GetBranchStatsAsync(Guid branchId);

}
