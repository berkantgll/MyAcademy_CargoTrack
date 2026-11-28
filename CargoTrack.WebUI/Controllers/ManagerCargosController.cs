
using CargoTrack.Business.Abstract;
using CargoTrack.DTO.CargoDtos;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers;

[Authorize(Roles = "Manager")]
public class ManagerCargosController : Controller
{
    private const int PageSize = 10;

    private readonly ICargoService _cargoService;
    private readonly IEmployeeService _employeeService;
    private readonly UserManager<AppUser> _userManager;

    public ManagerCargosController(
        ICargoService cargoService,
        IEmployeeService employeeService,
        UserManager<AppUser> userManager)
    {
        _cargoService = cargoService;
        _employeeService = employeeService;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        int? status,
        string? type,
        int page = 1)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user?.BranchId == null)
            return Forbid();

        Guid branchId = user.BranchId.Value;

        page = Math.Max(1, page);

        search = string.IsNullOrWhiteSpace(search)
            ? null
            : search.Trim();

        if (search?.Length > 100)
            search = search[..100];

        if (status.HasValue &&
            !Enum.IsDefined(typeof(CargoStatus), status.Value))
        {
            status = null;
        }

        if (type != "Standard" && type != "Urgent")
            type = null;

        var result = await _cargoService
            .SearchBranchPageAsync(
                branchId,
                search,
                status,
                type,
                page,
                PageSize);

        var stats = await _cargoService
            .GetBranchStatsAsync(branchId);

        int totalPages = Math.Max(
            1,
            (int)Math.Ceiling(
                result.TotalCount / (double)PageSize));

        if (page > totalPages)
        {
            return RedirectToAction(nameof(Index), new
            {
                search,
                status,
                type,
                page = totalPages
            });
        }

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalCount = result.TotalCount;

        ViewBag.StatsTotal = stats.Total;
        ViewBag.StatsActive = stats.Active;
        ViewBag.StatsDelivered = stats.Delivered;
        ViewBag.StatsProblems = stats.Problems;

        ViewBag.Search = search;
        ViewBag.FilterStatus = status;
        ViewBag.FilterType = type;

        return View(result.Items);
    }

    [HttpGet]
    public async Task<IActionResult> Status(Guid id)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user?.BranchId == null)
            return Forbid();

        var cargo = await _cargoService.GetManagerCargoAsync(
            user.BranchId.Value,
            id);

        if (cargo == null)
            return NotFound();

        var employees = await _employeeService
            .GetByBranchIdAsync(user.BranchId.Value);

        ViewBag.TrackingNumber = cargo.TrackingNumber;
        ViewBag.CurrentStatus = cargo.Status;

        ViewBag.Employees = employees
            .Where(x => x.IsActive)
            .ToList();

        return View(new ChangeCargoStatusDto
        {
            CargoId = id
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Status(ChangeCargoStatusDto dto)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user?.BranchId == null)
            return Forbid();

        if (dto.CargoId == Guid.Empty)
            return BadRequest();

        var success = await _cargoService
            .ChangeCargoStatusForBranchAsync(
                user.BranchId.Value,
                dto);

        TempData[success ? "Success" : "Error"] = success
            ? "Kargo durumu başarıyla güncellendi."
            : "Bu kargo için yetkiniz yok veya durum geçişi geçersiz.";

        return RedirectToAction(nameof(Index));
    }
}
