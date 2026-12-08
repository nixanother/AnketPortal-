using System.ComponentModel.DataAnnotations;

namespace AnketPortal.ViewModels
{
    // Yönetim panelindeki kullanıcı listesi için.
    // BaseModel'den türemiyor çünkü Identity'de kullanıcı Id'si int değil string.
    // Şifre alanı bilerek YOK: hash'lenmiş şifre bile view'a gönderilmez.
    public class UserModel
    {
        public string Id { get; set; } = string.Empty;

        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        public string? PhotoUrl { get; set; }

        // Kullanıcının rolü (AutoMapper doldurmaz, controller'da UserManager ile bulunur)
        [Display(Name = "Rol")]
        public string Role { get; set; } = string.Empty;
    }
}
