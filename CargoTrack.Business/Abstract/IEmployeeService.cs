
using CargoTrack.DTO.EmployeeDtos;

namespace CargoTrack.Business.Abstract;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync();

    Task<List<EmployeeDto>> GetByBranchIdAsync(Guid branchId);

    Task<EmployeeDto?> GetByIdAsync(Guid id);

    Task<Guid> SaveAsync(EmployeeDto dto);

    Task<bool> DeleteAsync(Guid id);
}
