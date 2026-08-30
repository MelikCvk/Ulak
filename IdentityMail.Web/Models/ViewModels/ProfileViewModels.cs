using System.ComponentModel.DataAnnotations;

namespace IdentityMail.Web.Models.ViewModels;

public class ProfileEditViewModel
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public string? CurrentImageUrl { get; set; }
    public IFormFile? ProfileImage { get; set; }
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Mevcut şifre zorunludur."), DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifre zorunludur."), DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Compare("NewPassword", ErrorMessage = "Şifreler eşleşmiyor."), DataType(DataType.Password)]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}