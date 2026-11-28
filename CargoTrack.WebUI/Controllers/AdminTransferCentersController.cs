
using CargoTrack.Business.Abstract;
using CargoTrack.DTO.TransferCenterDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers;

[Authorize(Roles = "Admin")]
public class AdminTransferCentersController : Controller
{
    private readonly ITransferCenterService _centerService;

    public AdminTransferCentersController(
        ITransferCenterService centerService)
    {
        _centerService = centerService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var centers = await _centerService.GetAllAsync();
        return View(centers);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        TransferCenterDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] =
                "Merkez kodu, adı ve şehir bilgilerini kontrol edin.";

            return RedirectToAction(nameof(Index));
        }

        try
        {
            dto.Id = Guid.Empty;
            dto.IsActive = true;

            await _centerService.SaveAsync(dto);

            TempData["Success"] =
                "Transfer merkezi başarıyla oluşturuldu.";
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

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var center = await _centerService.GetByIdAsync(id);

        if (center == null)
            return NotFound();

        return View(center);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        TransferCenterDto dto)
    {
        if (dto.Id == Guid.Empty)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            await _centerService.SaveAsync(dto);

            TempData["Success"] =
                "Transfer merkezi başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
        }

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            bool deleted = await _centerService.DeleteAsync(id);

            TempData[deleted ? "Success" : "Error"] =
                deleted
                    ? "Transfer merkezi silindi."
                    : "Transfer merkezi bulunamadı.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
