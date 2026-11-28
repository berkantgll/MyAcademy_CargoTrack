
using CargoTrack.Business.Abstract;
using CargoTrack.DTO.EmployeeDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers;

[Authorize(Roles = "Admin")]
public class AdminEmployeesController : Controller
{
    private readonly IEmployeeService _employeeService;
    private readonly IBranchService _branchService;

    public AdminEmployeesController(
        IEmployeeService employeeService,
        IBranchService branchService)
    {
        _employeeService = employeeService;
        _branchService = branchService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.Branches = (await _branchService.GetAllAsync())
            .Where(x => x.IsActive)
            .ToList();

        var employees = await _employeeService.GetAllAsync();

        return View(employees);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();

        var employee = await _employeeService.GetByIdAsync(id);

        if (employee == null)
            return NotFound();

        return Json(employee);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeeDto dto)
    {
        try
        {
            dto.Id = Guid.Empty;
            dto.IsActive = true;

            await _employeeService.SaveAsync(dto);

            TempData["Success"] = "Personel başarıyla oluşturuldu.";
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
    public async Task<IActionResult> Edit(EmployeeDto dto)
    {
        try
        {
            if (dto.Id == Guid.Empty)
            {
                TempData["Error"] = "Geçersiz personel kaydı.";
                return RedirectToAction(nameof(Index));
            }

            var existing = await _employeeService.GetByIdAsync(dto.Id);

            if (existing == null)
            {
                TempData["Error"] = "Personel bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            await _employeeService.SaveAsync(dto);

            TempData["Success"] = "Personel bilgileri güncellendi.";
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
                TempData["Error"] = "Geçersiz personel kaydı.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _employeeService.DeleteAsync(id);

            TempData[result ? "Success" : "Error"] = result
                ? "Personel kaydı silindi."
                : "Personel bulunamadı.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
