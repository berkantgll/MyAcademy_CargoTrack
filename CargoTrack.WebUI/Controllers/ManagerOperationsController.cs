
using CargoTrack.Business.Abstract;
using CargoTrack.DTO.CargoDtos;
using CargoTrack.DTO.EmployeeDtos;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers;

[Authorize(Roles = "Manager")]
public class ManagerOperationsController : Controller
{
    private readonly IManagerWorkspaceService _workspaceService;
    private readonly ICargoService _cargoService;
    private readonly IEmployeeService _employeeService;
    private readonly UserManager<AppUser> _userManager;

    public ManagerOperationsController(
        IManagerWorkspaceService workspaceService,
        ICargoService cargoService,
        IEmployeeService employeeService,
        UserManager<AppUser> userManager)
    {
        _workspaceService = workspaceService;
        _cargoService = cargoService;
        _employeeService = employeeService;
        _userManager = userManager;
    }

    private async Task<Guid?> GetBranchIdAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        return user?.BranchId;
    }

    private async Task<IActionResult> PageAsync(string page)
    {
        var branchId = await GetBranchIdAsync();

        if (!branchId.HasValue)
            return Forbid();

        var model = await _workspaceService.GetAsync(
            branchId.Value, page);

        return View("Index", model);
    }

    [HttpGet]
    public Task<IActionResult> Distribution()
        => PageAsync("distribution");

    [HttpGet]
    public Task<IActionResult> Verification()
        => PageAsync("verification");

    [HttpGet]
    public Task<IActionResult> Problems()
        => PageAsync("problems");

    [HttpGet]
    public Task<IActionResult> Daily()
        => PageAsync("daily");

    [HttpGet]
    public Task<IActionResult> Reports()
        => PageAsync("reports");

    [HttpGet]
    public async Task<IActionResult> Verify(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();

        var branchId = await GetBranchIdAsync();

        if (!branchId.HasValue)
            return Forbid();

        var cargo = await _cargoService
            .GetManagerCargoAsync(branchId.Value, id);

        if (cargo == null)
            return NotFound();

        // Form yalnızca dağıtımdaki kargolarda açılır.
        if (cargo.Status != CargoStatus.OutForDelivery)
        {
            TempData["Error"] =
                "Bu kargo şu anda teslimat doğrulamasına uygun değil.";

            return RedirectToAction(nameof(Verification));
        }

        var dashboard = await _workspaceService.GetAsync(
            branchId.Value, "verification");

        // Teslimat doğrulama yalnızca varış şubesinde yapılır.
        if (cargo.DestinationBranchName != dashboard.BranchName)
            return Forbid();

        var employees = await _employeeService.GetAllAsync();

        ViewBag.Employees = employees
            .Where(x =>
                x.IsActive &&
                x.BranchId == branchId.Value)
            .OrderBy(x => x.FullName)
            .ToList();

        ViewBag.TrackingNumber = cargo.TrackingNumber;
        ViewBag.BranchName = dashboard.BranchName;

        return View(new ChangeCargoStatusDto
        {
            CargoId = id,
            NewStatus = CargoStatus.Delivered
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Verify(
        ChangeCargoStatusDto dto)
    {
        var branchId = await GetBranchIdAsync();

        if (!branchId.HasValue)
            return Forbid();

        if (dto.CargoId == Guid.Empty)
            return BadRequest();

        // İstemcinin gönderdiği durum alanına güvenmiyoruz.
        dto.NewStatus = CargoStatus.Delivered;

        var success = await _cargoService
            .ChangeCargoStatusForBranchAsync(
                branchId.Value, dto);

        TempData[success ? "Success" : "Error"] = success
            ? "Teslimat doğrulandı ve kargo teslim edildi."
            : "Teslimat gerçekleştirilemedi. Kod, personel ve kargo durumunu kontrol edin.";

        return RedirectToAction(nameof(Verification));
    }
}
