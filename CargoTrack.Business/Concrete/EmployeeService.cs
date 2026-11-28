
using CargoTrack.Business.Abstract;
using CargoTrack.DataAccess.Repositories.Abstract;
using CargoTrack.DTO.EmployeeDtos;
using CargoTrack.Entity.Entities;
using FluentValidation;
using Mapster;
using System.Text.Json;

namespace CargoTrack.Business.Concrete;

public class EmployeeService : IEmployeeService
{
    private readonly IRepository<Employee> _repository;
    private readonly IRepository<Branch> _branchRepository;
    private readonly IRepository<AuditLog> _auditRepository;
    private readonly ICurrentUserContext _currentUser;
    private readonly IValidator<EmployeeDto> _validator;

    public EmployeeService(
        IRepository<Employee> repository,
        IRepository<Branch> branchRepository,
        IRepository<AuditLog> auditRepository,
        ICurrentUserContext currentUser,
        IValidator<EmployeeDto> validator)
    {
        _repository = repository;
        _branchRepository = branchRepository;
        _auditRepository = auditRepository;
        _currentUser = currentUser;
        _validator = validator;
    }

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
                    employee.BranchId,
                    out var name)
                    ? name
                    : string.Empty;
        }

        return result;
    }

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

        var branch = await _branchRepository
            .GetByIdAsync(branchId);

        var result = branchEmployees.Adapt<List<EmployeeDto>>();

        foreach (var employee in result)
        {
            employee.BranchName =
                branch?.BranchName ?? string.Empty;
        }

        return result;
    }

    public async Task<EmployeeDto?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
            return null;

        var dto = employee.Adapt<EmployeeDto>();

        var branch = await _branchRepository
            .GetByIdAsync(employee.BranchId);

        dto.BranchName = branch?.BranchName ?? string.Empty;

        return dto;
    }

    public async Task<Guid> SaveAsync(EmployeeDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var validation = await _validator.ValidateAsync(dto);

        if (!validation.IsValid)
        {
            throw new ArgumentException(
                string.Join(" ",
                    validation.Errors.Select(x => x.ErrorMessage)));
        }

        var branch = await _branchRepository
            .GetByIdAsync(dto.BranchId);

        if (branch == null || !branch.IsActive)
        {
            throw new InvalidOperationException(
                "Geçerli ve aktif bir şube seçilmelidir.");
        }

        string code = dto.EmployeeCode.Trim().ToUpperInvariant();

        var employees = await _repository.GetAllAsync();

        bool duplicate = employees.Any(x =>
            x.Id != dto.Id &&
            string.Equals(
                x.EmployeeCode,
                code,
                StringComparison.OrdinalIgnoreCase));

        if (duplicate)
        {
            throw new InvalidOperationException(
                "Bu çalışan kodu zaten kullanılıyor.");
        }

        bool isNew = dto.Id == Guid.Empty;

        Employee employee;
        string? oldValues = null;

        if (isNew)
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

            oldValues = Snapshot(employee);
            employee.UpdatedDate = DateTime.UtcNow;
        }

        employee.EmployeeCode = code;
        employee.FullName = dto.FullName.Trim();
        employee.PhoneNumber = dto.PhoneNumber.Trim();
        employee.BranchId = dto.BranchId;
        employee.IsActive = dto.IsActive;

        AddAudit(
            employee,
            isNew ? "Create" : "Update",
            oldValues);

        await _repository.SaveChangesAsync();

        return employee.Id;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
            return false;

        string oldValues = Snapshot(employee);

        employee.IsActive = false;
        employee.UpdatedDate = DateTime.UtcNow;

        _repository.Delete(employee);

        AddAudit(employee, "Delete", oldValues);

        await _repository.SaveChangesAsync();

        return true;
    }

    private static string Snapshot(Employee employee)
    {
        // Telefon numarası Audit Log'a eklenmiyor.
        return JsonSerializer.Serialize(new
        {
            employee.EmployeeCode,
            employee.BranchId,
            employee.IsActive,
            employee.IsDeleted
        });
    }

    private void AddAudit(
        Employee employee,
        string actionType,
        string? oldValues)
    {
        var now = DateTime.UtcNow;

        _auditRepository.Add(new AuditLog
        {
            CreatedDate = now,
            ActionDate = now,
            EntityName = nameof(Employee),
            EntityId = employee.Id,
            ActionType = actionType,
            PerformedBy = _currentUser.UserName,
            Description =
                $"Personel kaydı için {actionType} işlemi.",
            OldValues = oldValues,
            NewValues = Snapshot(employee)
        });
    }
}
