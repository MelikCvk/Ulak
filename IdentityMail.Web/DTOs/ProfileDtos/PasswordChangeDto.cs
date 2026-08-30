using System.ComponentModel.DataAnnotations;

namespace IdentityMail.Web.DTOs.ProfileDtos
{
    public class PasswordChangeDto
    {
        [Display(Name = "Mevcut Şifre")]
        [Required(ErrorMessage = "Mevcut şifrenizi girmeniz zorunludur.")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }

        [Display(Name = "Yeni Şifre")]
        [Required(ErrorMessage = "Yeni şifre alanı zorunludur.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Şifreniz en az 6 karakter olmalıdır.")]
        public string NewPassword { get; set; }

        [Display(Name = "Yeni Şifre (Tekrar)")]
        [Required(ErrorMessage = "Yeni şifrenizi tekrar girmeniz zorunludur.")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Girdiğiniz yeni şifreler birbiriyle uyuşmuyor.")]
        public string ConfirmNewPassword { get; set; }
    }
}