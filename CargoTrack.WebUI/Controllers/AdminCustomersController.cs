
using CargoTrack.Business.Abstract;
using CargoTrack.DTO.CustomerDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers;

[Authorize(Roles = "Admin")]
public class AdminCustomersController : Controller
{
    private readonly ICustomerService _customerService;

    public AdminCustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var customers = await _customerService.GetAllAsync();
        return View(customers);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var customer = await _customerService.GetByIdAsync(id);

        if (customer == null)
            return NotFound();

        return Json(customer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CustomerDto dto)
    {
        try
        {
            dto.Id = Guid.Empty;

            await _customerService.SaveAsync(dto);

            TempData["Success"] = "Müşteri başarıyla oluşturuldu.";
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
    public async Task<IActionResult> Edit(CustomerDto dto)
    {
        try
        {
            if (dto.Id == Guid.Empty)
            {
                TempData["Error"] = "Geçersiz müşteri kaydı.";
                return RedirectToAction(nameof(Index));
            }

            var existing = await _customerService.GetByIdAsync(dto.Id);

            if (existing == null)
            {
                TempData["Error"] = "Müşteri bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            await _customerService.SaveAsync(dto);

            TempData["Success"] = "Müşteri bilgileri güncellendi.";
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
            var deleted = await _customerService.DeleteAsync(id);

            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Müşteri kaydı başarıyla pasife alındı."
                : "Müşteri bulunamadı.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
