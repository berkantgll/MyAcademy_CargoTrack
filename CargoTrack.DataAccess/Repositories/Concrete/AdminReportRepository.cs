
using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Reports;
using CargoTrack.DataAccess.Repositories.Abstract;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Concrete;

public class AdminReportRepository : IAdminReportRepository
{
    private readonly CargoTrackDbContext _context;

    public AdminReportRepository(CargoTrackDbContext context)
    {
        _context = context;
    }

    public async Task<AdminReportSnapshot> GetReportAsync()
    {
        DateTime today = DateTime.UtcNow.Date;
        DateTime tomorrow = today.AddDays(1);
        DateTime sevenDaysAgo = today.AddDays(-6);

        var cargos = _context.Set<Cargo>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        var movements = _context.Set<CargoMovement>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        var result = new AdminReportSnapshot();

        // 1. Genel kargo durumları
        result.StatusDistribution = await cargos
            .GroupBy(x => x.Status)
            .Select(g => new ReportStatusRow
            {
                Status = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        result.TotalCargos =
            result.StatusDistribution.Sum(x => x.Count);

        result.DeliveredCargos =
            result.StatusDistribution
                .Where(x => x.Status == CargoStatus.Delivered)
                .Sum(x => x.Count);

        result.ReturnedCargos =
            result.StatusDistribution
                .Where(x => x.Status == CargoStatus.ReturnedToSender)
                .Sum(x => x.Count);

        // 2. SLA - tamamlanmamış ve süresi geçmiş kargolar
        result.DelayedCargos = await cargos.CountAsync(x =>
            x.EstimatedDeliveryDate < today &&
            x.Status != CargoStatus.Delivered &&
            x.Status != CargoStatus.ReturnedToSender);

        // 3. Zamanında teslimatlar
        result.OnTimeDeliveries = await cargos.CountAsync(x =>
            x.Status == CargoStatus.Delivered &&
            x.DeliveredAt.HasValue &&
            x.DeliveredAt.Value.Date <=
                x.EstimatedDeliveryDate.Date);

        // 4. Ortalama teslimat süresi
        var averageMinutes = await cargos
            .Where(x =>
                x.Status == CargoStatus.Delivered &&
                x.DeliveredAt.HasValue)
            .AverageAsync(x =>
                (double?)EF.Functions.DateDiffMinute(
                    x.CreatedDate,
                    x.DeliveredAt!.Value));

        result.AverageDeliveryHours =
            Math.Round((averageMinutes ?? 0) / 60, 1);

        // 5. Aktif şube ve personeller
        result.ActiveBranches =
            await _context.Set<Branch>()
                .CountAsync(x => !x.IsDeleted && x.IsActive);

        result.ActiveEmployees =
            await _context.Set<Employee>()
                .CountAsync(x => !x.IsDeleted && x.IsActive);

        // 6. En fazla gönderi yapan şubeler
        result.TopSendingBranches = await cargos
            .GroupBy(x => x.OriginBranch.BranchName)
            .Select(g => new ReportBranchRow
            {
                BranchName = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync();

        // 7. En fazla teslimat yapan şubeler
        result.TopDeliveringBranches = await cargos
            .Where(x => x.Status == CargoStatus.Delivered)
            .GroupBy(x => x.DestinationBranch.BranchName)
            .Select(g => new ReportBranchRow
            {
                BranchName = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync();

        // 8. Son yedi günde oluşturulan gönderiler
        var dailyCounts = await cargos
            .Where(x =>
                x.CreatedDate >= sevenDaysAgo &&
                x.CreatedDate < tomorrow)
            .GroupBy(x => x.CreatedDate.Date)
            .Select(g => new ReportDayRow
            {
                Date = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        result.Last7Days = Enumerable.Range(0, 7)
            .Select(i =>
            {
                var date = sevenDaysAgo.AddDays(i);

                return new ReportDayRow
                {
                    Date = date,
                    Count = dailyCounts
                        .FirstOrDefault(x => x.Date == date)
                        ?.Count ?? 0
                };
            })
            .ToList();

        // 9. Şube bazlı kargo sonuçları
        // Her kargoyu varış şubesinin performansına yazar.
        var branchResults = await cargos
            .GroupBy(x => x.DestinationBranchId)
            .Select(g => new
            {
                BranchId = g.Key,
                Total = g.Count(),

                Delivered = g.Count(x =>
                    x.Status == CargoStatus.Delivered),

                Returned = g.Count(x =>
                    x.Status == CargoStatus.ReturnedToSender),

                Delayed = g.Count(x =>
                    x.EstimatedDeliveryDate < today &&
                    x.Status != CargoStatus.Delivered &&
                    x.Status != CargoStatus.ReturnedToSender)
            })
            .ToListAsync();

        // 10. Şubelerin bugünkü hareket kayıtları
        var todayBranchMovements = await movements
            .Where(x =>
                x.BranchId.HasValue &&
                x.MovementDate >= today &&
                x.MovementDate < tomorrow)
            .GroupBy(x => x.BranchId!.Value)
            .Select(g => new
            {
                BranchId = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        var branchIds = branchResults
            .Select(x => x.BranchId)
            .Concat(todayBranchMovements.Select(x => x.BranchId))
            .Distinct()
            .ToArray();

        var branches = await _context.Set<Branch>()
            .AsNoTracking()
            .Where(x => branchIds.Contains(x.Id))
            .Select(x => new
            {
                x.Id,
                x.BranchName
            })
            .ToListAsync();

        result.BranchPerformance = branches
            .Select(branch =>
            {
                var cargoData = branchResults
                    .FirstOrDefault(x => x.BranchId == branch.Id);

                var movementData = todayBranchMovements
                    .FirstOrDefault(x => x.BranchId == branch.Id);

                return new ReportBranchPerformanceRow
                {
                    BranchName = branch.BranchName,
                    TotalCargos = cargoData?.Total ?? 0,
                    DeliveredCount = cargoData?.Delivered ?? 0,
                    ReturnedCount = cargoData?.Returned ?? 0,
                    DelayedCount = cargoData?.Delayed ?? 0,
                    TodayMovementCount = movementData?.Count ?? 0
                };
            })
            .OrderByDescending(x => x.TodayMovementCount)
            .ThenBy(x => x.BranchName)
            .ToList();

        // 11. Personel bazlı başarılı teslimatlar
        var deliveredByEmployee = await _context.Set<Delivery>()
            .AsNoTracking()
            .Where(x =>
                !x.IsDeleted &&
                x.VerifiedAt.HasValue &&
                x.DeliveredByEmployeeId.HasValue)
            .GroupBy(x => x.DeliveredByEmployeeId!.Value)
            .Select(g => new
            {
                EmployeeId = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        // 12. Personel bazlı başarısız denemeler
        var failedByEmployee = await _context.Set<DeliveryException>()
            .AsNoTracking()
            .Where(x =>
                !x.IsDeleted &&
                x.EmployeeId.HasValue)
            .GroupBy(x => x.EmployeeId!.Value)
            .Select(g => new
            {
                EmployeeId = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        // 13. Personel bazlı günlük işlem sayısı
        var todayEmployeeMovements = await movements
            .Where(x =>
                x.EmployeeId.HasValue &&
                x.MovementDate >= today &&
                x.MovementDate < tomorrow)
            .GroupBy(x => x.EmployeeId!.Value)
            .Select(g => new
            {
                EmployeeId = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        var employeeIds = deliveredByEmployee
            .Select(x => x.EmployeeId)
            .Concat(failedByEmployee.Select(x => x.EmployeeId))
            .Concat(todayEmployeeMovements.Select(x => x.EmployeeId))
            .Distinct()
            .ToArray();

        var employees = await _context.Set<Employee>()
            .AsNoTracking()
            .Where(x => employeeIds.Contains(x.Id))
            .Select(x => new
            {
                x.Id,
                x.FullName
            })
            .ToListAsync();

        result.EmployeePerformance = employees
            .Select(employee => new ReportEmployeeRow
            {
                EmployeeName = employee.FullName,

                DeliveredCount = deliveredByEmployee
                    .FirstOrDefault(x =>
                        x.EmployeeId == employee.Id)?.Count ?? 0,

                FailedCount = failedByEmployee
                    .FirstOrDefault(x =>
                        x.EmployeeId == employee.Id)?.Count ?? 0,

                TodayMovementCount = todayEmployeeMovements
                    .FirstOrDefault(x =>
                        x.EmployeeId == employee.Id)?.Count ?? 0
            })
            .OrderByDescending(x => x.TodayMovementCount)
            .ThenByDescending(x => x.DeliveredCount)
            .Take(10)
            .ToList();

        return result;
    }
}
