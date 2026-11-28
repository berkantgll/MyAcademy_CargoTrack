
using CargoTrack.Business.Abstract;
using CargoTrack.DTO.DashboardDtos;
using CargoTrack.Entity.Enums;

namespace CargoTrack.Business.Concrete;

public class ManagerWorkspaceService : IManagerWorkspaceService
{
    private readonly ICargoService _cargoService;
    private readonly IManagerDashboardService _dashboardService;

    public ManagerWorkspaceService(
        ICargoService cargoService,
        IManagerDashboardService dashboardService)
    {
        _cargoService = cargoService;
        _dashboardService = dashboardService;
    }

    public async Task<ManagerWorkspaceDto> GetAsync(
        Guid branchId,
        string page)
    {
        if (branchId == Guid.Empty)
        {
            throw new ArgumentException(
                "Geçersiz şube kimliği.",
                nameof(branchId));
        }

        var dashboard = await _dashboardService
            .GetAsync(branchId);

        // Servis yalnızca bu şubeyle ilişkili gönderileri getirir.
        var allCargos = await _cargoService
            .GetByBranchIdAsync(branchId);

        // Şube adı yerine benzersiz ID ile kontrol yapıyoruz.
        var destinationCargos = allCargos
            .Where(x => x.DestinationBranchId == branchId)
            .ToList();

        IEnumerable<CargoTrack.DTO.CargoDtos.CargoListDto> selected =
            page switch
            {
                "distribution" => destinationCargos.Where(x =>
                    x.Status == CargoStatus.AtDestinationBranch ||
                    x.Status == CargoStatus.OutForDelivery),

                "verification" => destinationCargos.Where(x =>
                    x.Status == CargoStatus.OutForDelivery),

                "problems" => allCargos.Where(x =>
                    x.Status == CargoStatus.DeliveryFailed ||
                    x.Status == CargoStatus.ReturnInProgress ||
                    x.Status == CargoStatus.ReturnedToSender),

                _ => allCargos
            };

        var statusGroups = allCargos
            .GroupBy(x => x.Status)
            .OrderBy(x => (int)x.Key)
            .Select(group => new ManagerStatusSummaryDto
            {
                Status = group.Key,
                Count = group.Count(),

                Percentage = allCargos.Count == 0
                    ? 0
                    : Math.Round(
                        group.Count() * 100m / allCargos.Count,
                        1)
            })
            .ToList();

        return new ManagerWorkspaceDto
        {
            Page = page,

            BranchName = dashboard.BranchName,

            TotalCargos = allCargos.Count,

            TodayIncoming = dashboard.TodayIncoming,

            TodayOutgoing = dashboard.TodayOutgoing,

            OutForDelivery = dashboard.OutForDelivery,

            DeliveredToday = dashboard.DeliveredToday,

            DelayedCargos = dashboard.DelayedCargos,

            ProblematicCargos = dashboard.ProblematicCargos,

            Cargos = selected
                .OrderByDescending(x => x.CreatedDate)
                .ToList(),

            RecentMovements = dashboard.RecentMovements
                .OrderByDescending(x => x.MovementDate)
                .ToList(),

            StatusSummary = statusGroups
        };
    }
}
