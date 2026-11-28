
using CargoTrack.DataAccess.Context;
using CargoTrack.DTO.UserDtos;
using CargoTrack.Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.WebUI.Controllers;

[Authorize(Roles = "User")]
public class UserProfileController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly CargoTrackDbContext _context;

    public UserProfileController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        CargoTrackDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user?.CustomerId == null)
            return Forbid();

        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == user.CustomerId.Value);

        if (customer == null)
            return NotFound();

        var model = new UserProfileDto
        {
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            PhoneNumber = customer.PhoneNumber,
            Email = user.Email ?? customer.Email ?? ""
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(UserProfileDto dto)
    {
        // Bu formda e-posta değiştirilmiyor.
        ModelState.Remove(nameof(UserProfileDto.Email));

        if (!ModelState.IsValid)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            dto.Email = currentUser?.Email ?? "";

            return View("Index", dto);
        }

        var user = await _userManager.GetUserAsync(User);

        if (user?.CustomerId == null)
            return Forbid();

        var customer = await _context.Customers
            .FirstOrDefaultAsync(x =>
                x.Id == user.CustomerId.Value);

        if (customer == null)
            return NotFound();

        string firstName = dto.FirstName.Trim();
        string lastName = dto.LastName.Trim();
        string phone = dto.PhoneNumber.Trim();

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            customer.FirstName = firstName;
            customer.LastName = lastName;
            customer.PhoneNumber = phone;

            // Identity kullanıcısındaki telefon da güncellenir.
            // UserManager güncellemesi aynı DbContext'i kullanır.
            user.PhoneNumber = phone;

            var identityResult = await _userManager.UpdateAsync(user);

            if (!identityResult.Succeeded)
            {
                await transaction.RollbackAsync();

                foreach (var error in identityResult.Errors)
                {
                    ModelState.AddModelError(
                        "", error.Description);
                }

                dto.Email = user.Email ?? "";

                return View("Index", dto);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            await _signInManager.RefreshSignInAsync(user);

            TempData["Success"] =
                "Profil bilgileriniz başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }
        catch
        {
            await transaction.RollbackAsync();

            ModelState.AddModelError(
                "",
                "Profil güncellenirken bir hata oluştu.");

            dto.Email = user.Email ?? "";

            return View("Index", dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(
        UserChangePasswordDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["PasswordError"] =
                string.Join(" ",
                    ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage));

            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.GetUserAsync(User);

        if (user?.CustomerId == null)
            return Forbid();

        var result = await _userManager.ChangePasswordAsync(
            user,
            dto.CurrentPassword,
            dto.NewPassword);

        if (!result.Succeeded)
        {
            TempData["PasswordError"] =
                string.Join(" ",
                    result.Errors.Select(x => x.Description));

            return RedirectToAction(nameof(Index));
        }

        await _signInManager.RefreshSignInAsync(user);

        TempData["Success"] =
            "Şifreniz başarıyla değiştirildi.";

        return RedirectToAction(nameof(Index));
    }
}
