
using CargoTrack.Business.Abstract;
using CargoTrack.Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers;

[Authorize(Roles = "Manager")]
public class ManagerEmployeesController : Controller
{
    private readonly IEmployeeService _employeeService;
    private readonly UserManager<AppUser> _userManager;

    public ManagerEmployeesController(
        IEmployeeService employeeService,
        UserManager<AppUser> userManager)
    {
        _employeeService = employeeService;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user?.BranchId == null)
            return Forbid();

        var employees = await _employeeService
            .GetByBranchIdAsync(user.BranchId.Value);

        ViewBag.BranchName = employees.FirstOrDefault()?.BranchName
                             ?? "Bağlı Şube";

        return View(employees);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();

        var user = await _userManager.GetUserAsync(User);

        if (user?.BranchId == null)
            return Forbid();

        var employee = await _employeeService.GetByIdAsync(id);

        if (employee == null ||
            employee.BranchId != user.BranchId.Value)
        {
            return NotFound();
        }

        return Json(employee);
    }
}
