using System.ComponentModel.DataAnnotations;

namespace AnketPortal.ViewModels
{
    // Kullanıcı bilgilerini ekranda göstermek için kullanılır.
    // Şifre (Password) alanı bilerek YOK: hash'lenmiş şifre bile view'a gönderilmez.
    // User <-> UserModel dönüşümünü AutoMapper yapar (Mapping/MapProfile.cs).
    public class UserModel : BaseModel
    {
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Rol")]
        public string Role { get; set; } = string.Empty;

        public string? PhotoUrl { get; set; }
    }
}
