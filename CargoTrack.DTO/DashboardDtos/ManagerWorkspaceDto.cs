
using CargoTrack.DTO.CargoDtos;
using CargoTrack.Entity.Enums;

namespace CargoTrack.DTO.DashboardDtos;

public class ManagerWorkspaceDto
{
    public string Page { get; set; } = string.Empty;

    public string BranchName { get; set; } = string.Empty;

    // Şube istatistikleri
    public int TotalCargos { get; set; }

    public int TodayIncoming { get; set; }

    public int TodayOutgoing { get; set; }

    public int OutForDelivery { get; set; }

    public int DeliveredToday { get; set; }

    public int DelayedCargos { get; set; }

    public int ProblematicCargos { get; set; }

    // Şubeye ait kargo listesi
    public List<CargoListDto> Cargos { get; set; } = new();

    // Son kargo hareketleri
    // ManagerMovementDto zaten ManagerDashboardDto.cs içinde mevcut.
    public List<ManagerMovementDto> RecentMovements { get; set; } = new();

    // Raporlama için kargo durum dağılımı
    public List<ManagerStatusSummaryDto> StatusSummary { get; set; } = new();
}

public class ManagerStatusSummaryDto
{
    public CargoStatus Status { get; set; }

    public int Count { get; set; }

    public decimal Percentage { get; set; }
}
