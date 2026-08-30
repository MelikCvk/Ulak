using System.ComponentModel.DataAnnotations;

namespace IdentityMail.Web.DTOs.UserDtos
{
    public class ResetPasswordDto
    {
        [Display(Name = "Yeni Şifre")]
        [Required(ErrorMessage = "Yeni şifre alanı girmek zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Yeni Şifre (Tekrar)")]
        [Required(ErrorMessage = "Yeni şifre tekrar alanı girmek zorunludur.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Şifreler birbiriyle uyuşmuyor.")]
        public string ConfirmPassword { get; set; }
    }
}