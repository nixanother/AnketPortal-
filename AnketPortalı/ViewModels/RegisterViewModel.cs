using System.ComponentModel.DataAnnotations;

namespace AnketPortal.ViewModels
{
    // Kayıt formundan gelen bilgiler. Veritabanına doğrudan bu sınıf değil,
    // bundan oluşturulan User nesnesi kaydedilir.
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [Compare("Password", ErrorMessage = "Şifreler uyuşmuyor.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre (Tekrar)")]
        public string PasswordConfirm { get; set; } = string.Empty;

        // Profil fotoğrafı isteğe bağlı
        [Display(Name = "Profil Fotoğrafı")]
        public IFormFile? PhotoFile { get; set; }
    }
}
