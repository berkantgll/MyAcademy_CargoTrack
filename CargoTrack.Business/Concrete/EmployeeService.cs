
using CargoTrack.Business.Abstract;
using CargoTrack.DataAccess.Repositories.Abstract;
using CargoTrack.DTO.EmployeeDtos;
using CargoTrack.Entity.Entities;
using FluentValidation;
using Mapster;

namespace CargoTrack.Business.Concrete;

public class EmployeeService : IEmployeeService
{
    private readonly IRepository<Employee> _repository;
    private readonly IRepository<Branch> _branchRepository;
    private readonly IValidator<EmployeeDto> _validator;

    public EmployeeService(
        IRepository<Employee> repository,
        IRepository<Branch> branchRepository,
        IValidator<EmployeeDto> validator)
    {
        _repository = repository;
        _branchRepository = branchRepository;
        _validator = validator;
    }

    // Bütün personeller - Admin
    public async Task<List<EmployeeDto>> GetAllAsync()
    {
        var employees = await _repository.GetAllAsync();
        var branches = await _branchRepository.GetAllAsync();

        var branchNames = branches.ToDictionary(
            x => x.Id,
            x => x.BranchName);

        var result = employees.Adapt<List<EmployeeDto>>();

        foreach (var employee in result)
        {
            employee.BranchName =
                branchNames.TryGetValue(
                    employee.BranchId, out var name)
                    ? name
                    : string.Empty;
        }

        return result;
    }

    // Yalnızca belirtilen şubedeki personeller
    public async Task<List<EmployeeDto>> GetByBranchIdAsync(
        Guid branchId)
    {
        if (branchId == Guid.Empty)
            return new List<EmployeeDto>();

        var employees = await _repository.GetAllAsync();

        var branchEmployees = employees
            .Where(x => x.BranchId == branchId)
            .OrderBy(x => x.FullName)
            .ToList();

        var branch = await _branchRepository.GetByIdAsync(branchId);
        var branchName = branch?.BranchName ?? string.Empty;

        var result = branchEmployees.Adapt<List<EmployeeDto>>();

        foreach (var employee in result)
        {
            employee.BranchName = branchName;
        }

        return result;
    }

    // ID ile personel getir
    public async Task<EmployeeDto?> GetByIdAsync(Guid id)
    {
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
            return null;

        var dto = employee.Adapt<EmployeeDto>();

        var branch = await _branchRepository
            .GetByIdAsync(employee.BranchId);

        dto.BranchName = branch?.BranchName ?? string.Empty;

        return dto;
    }

    // Personel ekle veya güncelle
    public async Task<Guid> SaveAsync(EmployeeDto dto)
    {
        // FluentValidation
        var validationResult = await _validator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            throw new ArgumentException(
                string.Join(" ",
                    validationResult.Errors
                        .Select(x => x.ErrorMessage)));
        }

        // Şube gerçekten var mı ve aktif mi?
        var branch = await _branchRepository
            .GetByIdAsync(dto.BranchId);

        if (branch == null || !branch.IsActive)
        {
            throw new InvalidOperationException(
                "Geçerli ve aktif bir şube seçilmelidir.");
        }

        string code = dto.EmployeeCode.Trim().ToUpperInvariant();

        // Personel kodu benzersiz olmalı.
        var employees = await _repository.GetAllAsync();

        if (employees.Any(x =>
            x.Id != dto.Id &&
            string.Equals(
                x.EmployeeCode,
                code,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                "Bu çalışan kodu zaten kullanılıyor.");
        }

        Employee employee;

        if (dto.Id == Guid.Empty)
        {
            employee = new Employee
            {
                CreatedDate = DateTime.UtcNow
            };

            _repository.Add(employee);
        }
        else
        {
            employee = await _repository.GetByIdAsync(dto.Id)
                ?? throw new InvalidOperationException(
                    "Çalışan bulunamadı.");

            employee.UpdatedDate = DateTime.UtcNow;
        }

        employee.EmployeeCode = code;
        employee.FullName = dto.FullName.Trim();
        employee.PhoneNumber = dto.PhoneNumber.Trim();
        employee.BranchId = dto.BranchId;
        employee.IsActive = dto.IsActive;

        await _repository.SaveChangesAsync();

        return employee.Id;
    }

    // Soft delete
    public async Task<bool> DeleteAsync(Guid id)
    {
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
            return false;

        employee.IsActive = false;
        employee.UpdatedDate = DateTime.UtcNow;

        _repository.Delete(employee);

        await _repository.SaveChangesAsync();

        return true;
    }
}
