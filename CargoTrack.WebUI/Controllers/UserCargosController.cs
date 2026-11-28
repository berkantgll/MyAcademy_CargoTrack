
using CargoTrack.Business.Abstract;
using CargoTrack.Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers;

[Authorize(Roles = "User")]
public class UserCargosController : Controller
{
    private const int PageSize = 10;

    private readonly ICargoService _cargoService;
    private readonly UserManager<AppUser> _userManager;

    public UserCargosController(
        ICargoService cargoService,
        UserManager<AppUser> userManager)
    {
        _cargoService = cargoService;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        string? category,
        int page = 1)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user?.CustomerId == null)
            return Forbid();

        page = Math.Max(1, page);

        search = string.IsNullOrWhiteSpace(search)
            ? null
            : search.Trim();

        // Gereksiz uzun sorguları sınırla.
        if (search?.Length > 100)
            search = search[..100];

        // İzin verilen filtreler dışında bir değer kullanma.
        if (category != "active" &&
            category != "delivered" &&
            category != "returned")
        {
            category = null;
        }

        Guid customerId = user.CustomerId.Value;

        var result = await _cargoService
            .SearchCustomerPageAsync(
                customerId,
                search,
                category,
                page,
                PageSize);

        var stats = await _cargoService
            .GetCustomerStatsAsync(customerId);

        int totalPages = Math.Max(
            1,
            (int)Math.Ceiling(
                result.TotalCount / (double)PageSize));

        if (page > totalPages)
        {
            return RedirectToAction(nameof(Index), new
            {
                search,
                category,
                page = totalPages
            });
        }

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;

        // Filtrelenmiş kayıt sayısı
        ViewBag.TotalCount = result.TotalCount;

        // Kullanıcının bütün kargolarını kapsayan istatistikler
        ViewBag.StatsTotal = stats.Total;
        ViewBag.StatsActive = stats.Active;
        ViewBag.StatsDelivered = stats.Delivered;
        ViewBag.StatsReturned = stats.Returned;

        // Form ve pagination aynı sorguyu korur.
        ViewBag.Search = search;
        ViewBag.Category = category;

        return View(result.Items);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user?.CustomerId == null)
            return Forbid();

        var cargo = await _cargoService.GetUserCargoDetailsAsync(
            user.CustomerId.Value,
            id);

        if (cargo == null)
            return NotFound();

        return View(cargo);
    }
}
