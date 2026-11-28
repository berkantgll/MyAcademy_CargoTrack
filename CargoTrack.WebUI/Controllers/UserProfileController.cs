
using CargoTrack.Business.Abstract;
using CargoTrack.DTO.UserDtos;
using CargoTrack.Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers;

[Authorize(Roles = "User")]
public class UserProfileController : Controller
{
    private readonly IUserProfileService _profileService;
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;

    public UserProfileController(
        IUserProfileService profileService,
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager)
    {
        _profileService = profileService;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user?.CustomerId == null)
            return Forbid();

        var model = await _profileService.GetProfileAsync(
            user.CustomerId.Value,
            user.Email ?? "");

        if (model == null)
            return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(UserProfileDto dto)
    {
        // E-posta bu formdan değiştirilemez.
        ModelState.Remove(nameof(UserProfileDto.Email));

        var user = await _userManager.GetUserAsync(User);

        if (user?.CustomerId == null)
            return Forbid();

        if (!ModelState.IsValid)
        {
            dto.Email = user.Email ?? "";
            return View("Index", dto);
        }

        var result = await _profileService.UpdateProfileAsync(
            user.Id,
            user.CustomerId.Value,
            dto);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }

            dto.Email = user.Email ?? "";
            return View("Index", dto);
        }

        // Kullanıcının mevcut oturum bilgilerini yenile.
        await _signInManager.RefreshSignInAsync(user);

        TempData["Success"] =
            "Profil bilgileriniz başarıyla güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(
        UserChangePasswordDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["PasswordError"] = string.Join(
                " ",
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
            TempData["PasswordError"] = string.Join(
                " ",
                result.Errors.Select(x => x.Description));

            return RedirectToAction(nameof(Index));
        }

        await _signInManager.RefreshSignInAsync(user);

        TempData["Success"] =
            "Şifreniz başarıyla değiştirildi.";

        return RedirectToAction(nameof(Index));
    }
}
