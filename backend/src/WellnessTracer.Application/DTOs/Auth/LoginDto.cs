using System.ComponentModel.DataAnnotations;

namespace WellnessTracer.Application.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage ="Lütfen e-mail adresinizi giriniz.")]
        [EmailAddress(ErrorMessage ="Geçersiz bir e-mail adresi.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage ="Lütfen şifrenizi giriniz.")]
        [StringLength(100,MinimumLength = 6, ErrorMessage ="Şifre en az 6 karakter olabilir.")]
        public string Password { get; set; } = string.Empty;
        
        public bool RememberMe { get; set; } = false;

        
    }
}   