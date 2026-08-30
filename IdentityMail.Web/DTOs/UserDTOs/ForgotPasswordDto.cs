using System.ComponentModel.DataAnnotations;

namespace IdentityMail.Web.DTOs.UserDtos
{
    public class ForgotPasswordDto
    {
        [Display(Name = "E-posta Adresi")]
        [Required(ErrorMessage = "E-posta adresini girmek zorunludur.")]
        [EmailAddress(ErrorMessage = "Lütfen geçerli bir e-posta adresi girin.")]
        public string Email { get; set; }
    }
}