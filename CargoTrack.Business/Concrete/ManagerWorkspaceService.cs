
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
            throw new ArgumentException("Geçersiz şube.");

        var dashboard = await _dashboardService.GetAsync(branchId);

        var allCargos = await _cargoService
            .GetByBranchIdAsync(branchId);


        var selected = page switch
        {
            "distribution" => allCargos.Where(x =>
                x.DestinationBranchName == dashboard.BranchName &&
                (x.Status == CargoStatus.AtDestinationBranch ||
                 x.Status == CargoStatus.OutForDelivery)),

            "verification" => allCargos.Where(x =>
                x.DestinationBranchName == dashboard.BranchName &&
                x.Status == CargoStatus.OutForDelivery),

            "problems" => allCargos.Where(x =>
                x.Status == CargoStatus.DeliveryFailed ||
                x.Status == CargoStatus.ReturnInProgress ||
                x.Status == CargoStatus.ReturnedToSender),

            _ => allCargos.AsEnumerable()
        };


        var statusGroups = allCargos
            .GroupBy(x => x.Status)
            .OrderBy(x => (int)x.Key)
            .Select(g => new ManagerStatusSummaryDto
            {
                Status = g.Key,
                Count = g.Count(),
                Percentage = allCargos.Count == 0
                    ? 0
                    : Math.Round(
                        (decimal)g.Count() * 100 /
                        allCargos.Count, 1)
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
