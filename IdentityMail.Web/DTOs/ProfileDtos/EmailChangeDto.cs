using System.ComponentModel.DataAnnotations;

namespace IdentityMail.Web.DTOs.ProfileDtos
{
    public class EmailChangeDto
    {
        [Display(Name = "Mevcut E-posta Adresiniz")]
        public string OldEmail { get; set; }

        [Display(Name = "Yeni E-posta Adresi")]
        [Required(ErrorMessage = "Yeni e-posta adresini girmek zorunludur.")]
        [EmailAddress(ErrorMessage = "Lütfen geçerli bir e-posta adresi formatı girin (örnek@mail.com).")]
        public string NewEmail { get; set; }
    }
}