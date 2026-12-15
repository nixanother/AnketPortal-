using System.ComponentModel.DataAnnotations;

namespace AnketPortal.ViewModels
{
    // Profil sayfasındaki "Bilgilerimi Güncelle" formu
    public class ProfileEditModel
    {
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        // Yeni fotoğraf seçilmezse eskisi kalır
        [Display(Name = "Yeni Profil Fotoğrafı")]
        public IFormFile? PhotoFile { get; set; }
    }
}
