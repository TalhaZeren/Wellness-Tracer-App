using System.ComponentModel.DataAnnotations;

namespace WellnessTracer.Application.DTOs.Auth
{
    public class RegisterDto
    {
        [Required(ErrorMessage ="Ad Zorunludur.")]
        [StringLength(50,MinimumLength = 2, ErrorMessage ="Ad en fazla 50 karakter olabilir.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad Zorunludur.")]
        [StringLength(50,MinimumLength = 2, ErrorMessage ="Ad en fazla 50 karakter olabilir.")]
        public string LastName { get; set; } = string.Empty;    


        [Required(ErrorMessage ="Email Zorunludur.")]
        [EmailAddress(ErrorMessage ="Geçersiz bir e-mail Adresi.")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage ="Lütfen bir kullanıcı adı giriniz.")]
        [StringLength(30,MinimumLength = 3, ErrorMessage ="Kullanıcı Adı en fazla 30 karakter olabilir.")]
        public string Username { get; set; } = string.Empty;    


        [Required(ErrorMessage ="Lütfen şifrenizi giriniz.")]
        [StringLength(100,MinimumLength = 6, ErrorMessage ="Şifre en az 6 karakter olabilir.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;


        [Required(ErrorMessage ="Lütfen şifreinizi doğrulayınız.")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty; 

        [Required(ErrorMessage ="Doğum tarihinizi giriniz.")]
        [DataType(DataType.Date)]
        public DateTime? DateofBirth { get; set; } = DateTime.UtcNow;

        public string? Gender { get; set; } 

    
    }
}