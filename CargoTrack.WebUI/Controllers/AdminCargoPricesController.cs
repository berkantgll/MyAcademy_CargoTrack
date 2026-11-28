
using CargoTrack.Business.Abstract;
using CargoTrack.DTO.CargoPriceDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers;

[Authorize(Roles = "Admin")]
public class AdminCargoPricesController : Controller
{
    private readonly ICargoPriceService _priceService;

    public AdminCargoPricesController(ICargoPriceService priceService)
    {
        _priceService = priceService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var prices = await _priceService.GetAllAsync();
        return View(prices);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();

        var price = await _priceService.GetByIdAsync(id);

        if (price == null)
            return NotFound();

        return Json(price);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CargoPriceDto dto)
    {
        try
        {
            dto.Id = Guid.Empty;
            dto.IsActive = true;

            await _priceService.SaveAsync(dto);

            TempData["Success"] =
                "Fiyat tarifesi başarıyla oluşturuldu.";
        }
        catch (ArgumentException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CargoPriceDto dto)
    {
        try
        {
            if (dto.Id == Guid.Empty)
            {
                TempData["Error"] = "Geçersiz fiyat tarifesi.";
                return RedirectToAction(nameof(Index));
            }

            var existing = await _priceService.GetByIdAsync(dto.Id);

            if (existing == null)
            {
                TempData["Error"] = "Fiyat tarifesi bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            await _priceService.SaveAsync(dto);

            TempData["Success"] =
                "Fiyat tarifesi başarıyla güncellendi.";
        }
        catch (ArgumentException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                TempData["Error"] = "Geçersiz fiyat tarifesi.";
                return RedirectToAction(nameof(Index));
            }

            var deleted = await _priceService.DeleteAsync(id);

            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Fiyat tarifesi silindi."
                : "Fiyat tarifesi bulunamadı.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
