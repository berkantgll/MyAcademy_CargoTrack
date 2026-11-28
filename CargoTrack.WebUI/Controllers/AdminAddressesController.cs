
using CargoTrack.Business.Abstract;
using CargoTrack.DTO.AddressDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers;

[Authorize(Roles = "Admin")]
public class AdminAddressesController : Controller
{
    private readonly IAddressService _addressService;

    public AdminAddressesController(IAddressService addressService)
    {
        _addressService = addressService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var addresses = await _addressService.GetAllAsync();
        return View(addresses);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();

        var address = await _addressService.GetByIdAsync(id);

        if (address == null)
            return NotFound();

        return Json(address);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AddressDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Adres bilgilerini kontrol edin.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            dto.Id = Guid.Empty;
            await _addressService.SaveAsync(dto);

            TempData["Success"] = "Adres başarıyla oluşturuldu.";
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
    public async Task<IActionResult> Edit(AddressDto dto)
    {
        if (dto.Id == Guid.Empty || !ModelState.IsValid)
        {
            TempData["Error"] = "Geçersiz adres bilgileri.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var existing = await _addressService.GetByIdAsync(dto.Id);

            if (existing == null)
            {
                TempData["Error"] = "Adres bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            await _addressService.SaveAsync(dto);

            TempData["Success"] = "Adres başarıyla güncellendi.";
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
                TempData["Error"] = "Geçersiz adres kaydı.";
                return RedirectToAction(nameof(Index));
            }

            var deleted = await _addressService.DeleteAsync(id);

            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Adres başarıyla silindi."
                : "Adres silinemedi. Adres bulunamıyor veya bir kargoyla ilişkili.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
