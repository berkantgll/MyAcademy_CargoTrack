
using System.Text.Json;
using CargoTrack.Business.Abstract;
using CargoTrack.DataAccess.Repositories.Abstract;
using CargoTrack.DTO.BranchDtos;
using CargoTrack.Entity.Entities;
using FluentValidation;
using Mapster;

namespace CargoTrack.Business.Concrete;

public class BranchService : IBranchService
{
    private readonly IRepository<Branch> _repository;
    private readonly IBranchUsageRepository _usageRepository;
    private readonly IRepository<AuditLog> _auditRepository;
    private readonly ICurrentUserContext _currentUser;
    private readonly IValidator<BranchDto> _validator;

    public BranchService(
        IRepository<Branch> repository,
        IBranchUsageRepository usageRepository,
        IRepository<AuditLog> auditRepository,
        ICurrentUserContext currentUser,
        IValidator<BranchDto> validator)
    {
        _repository = repository;
        _usageRepository = usageRepository;
        _auditRepository = auditRepository;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<List<BranchDto>> GetAllAsync()
    {
        var branches = await _repository.GetAllAsync();
        return branches.Adapt<List<BranchDto>>();
    }

    public async Task<BranchDto?> GetByIdAsync(Guid id)
    {
        var branch = await _repository.GetByIdAsync(id);
        return branch?.Adapt<BranchDto>();
    }

    public async Task<Guid> SaveAsync(BranchDto dto)
    {
        // FluentValidation: DTO doğrulaması
        var validationResult = await _validator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            throw new ArgumentException(
                string.Join(" ",
                    validationResult.Errors
                        .Select(x => x.ErrorMessage)));
        }

        string code = dto.BranchCode.Trim().ToUpperInvariant();

        // İş kuralı: Şube kodu benzersiz olmalı.
        var branches = await _repository.GetAllAsync();

        bool duplicate = branches.Any(x =>
            x.Id != dto.Id &&
            string.Equals(
                x.BranchCode,
                code,
                StringComparison.OrdinalIgnoreCase));

        if (duplicate)
        {
            throw new InvalidOperationException(
                "Bu şube kodu zaten kullanılıyor.");
        }

        bool isNew = dto.Id == Guid.Empty;

        Branch branch;
        string? oldValues = null;

        if (isNew)
        {
            branch = new Branch
            {
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            _repository.Add(branch);
        }
        else
        {
            branch = await _repository.GetByIdAsync(dto.Id)
                ?? throw new InvalidOperationException(
                    "Şube bulunamadı.");

            oldValues = Snapshot(branch);

            // Aktif şubeyi pasife almadan önce bağlantıları kontrol et.
            if (branch.IsActive && !dto.IsActive)
            {
                if (await _usageRepository.HasOpenCargosAsync(branch.Id))
                {
                    throw new InvalidOperationException(
                        "Açık kargoları olan şube pasife alınamaz.");
                }

                if (await _usageRepository.HasActiveAssignmentsAsync(branch.Id))
                {
                    throw new InvalidOperationException(
                        "Şubeye bağlı aktif personel veya kullanıcı var. " +
                        "Önce ilgili atamaları değiştirin.");
                }
            }

            branch.UpdatedDate = DateTime.UtcNow;
        }

        branch.BranchCode = code;
        branch.BranchName = dto.BranchName.Trim();
        branch.BranchCity = dto.BranchCity.Trim();

        branch.PhoneNumber =
            dto.PhoneNumber?.Trim() ?? string.Empty;

        // Yeni şubeler aktif olarak oluşturulur.
        branch.IsActive = isNew || dto.IsActive;

        AddAudit(
            branch,
            isNew ? "Create" : "Update",
            oldValues);

        await _repository.SaveChangesAsync();

        return branch.Id;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var branch = await _repository.GetByIdAsync(id);

        if (branch == null)
            return false;

        if (branch.IsActive)
        {
            throw new InvalidOperationException(
                "Şubeyi silmeden önce pasife alın.");
        }

        bool hasReferences =
            await _usageRepository.HasAnyReferencesAsync(id);

        if (hasReferences)
        {
            throw new InvalidOperationException(
                "Bu şubeye bağlı kargo, hareket, çalışan " +
                "veya kullanıcı kayıtları var. " +
                "Geçmişi korumak için şube silinemez.");
        }

        string oldValues = Snapshot(branch);

        branch.UpdatedDate = DateTime.UtcNow;

        // GenericRepository.Delete soft delete uygular.
        _repository.Delete(branch);

        AddAudit(branch, "Delete", oldValues);

        await _repository.SaveChangesAsync();

        return true;
    }

    private static string Snapshot(Branch branch)
    {
        return JsonSerializer.Serialize(new
        {
            branch.BranchCode,
            branch.BranchName,
            branch.BranchCity,
            branch.PhoneNumber,
            branch.IsActive,
            branch.IsDeleted
        });
    }

    private void AddAudit(
        Branch branch,
        string actionType,
        string? oldValues)
    {
        var now = DateTime.UtcNow;

        var audit = new AuditLog
        {
            CreatedDate = now,
            ActionDate = now,
            EntityName = nameof(Branch),
            EntityId = branch.Id,
            ActionType = actionType,
            PerformedBy = _currentUser.UserName,
            Description =
                $"{branch.BranchName} şubesi için {actionType} işlemi.",
            OldValues = oldValues,
            NewValues = Snapshot(branch)
        };

        _auditRepository.Add(audit);
    }
}
