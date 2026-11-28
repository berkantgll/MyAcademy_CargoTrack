
using System.ComponentModel.DataAnnotations;

namespace CargoTrack.DTO.UserDtos;

public class UserProfileDto
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(80, ErrorMessage = "Ad en fazla 80 karakter olabilir.")]
    [Display(Name = "Ad")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(80, ErrorMessage = "Soyad en fazla 80 karakter olabilir.")]
    [Display(Name = "Soyad")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [StringLength(30)]
    [Display(Name = "Telefon Numarası")]
    public string PhoneNumber { get; set; } = string.Empty;

    // E-posta yalnızca görüntülenir.
    // Değiştirmek ayrı bir doğrulama süreci gerektirir.
    public string Email { get; set; } = string.Empty;
}

public class UserChangePasswordDto
{
    [Required(ErrorMessage = "Mevcut şifrenizi giriniz.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mevcut Şifre")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifrenizi giriniz.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni Şifre")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifrenizi tekrar giriniz.")]
    [Compare(nameof(NewPassword),
        ErrorMessage = "Yeni şifreler uyuşmuyor.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni Şifre Tekrar")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
