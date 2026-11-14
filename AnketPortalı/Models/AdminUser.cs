using System.ComponentModel.DataAnnotations;

namespace AnketPortal.Models
{
    // Yönetici paneline giriş yapabilen kullanıcı
    public class AdminUser
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        // Şifre düz metin değil, tuzlanmış hash olarak saklanır
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // Yetkilendirmede kullanılan rol (şimdilik sadece "Admin")
        [Required, StringLength(30)]
        public string Role { get; set; } = "Admin";
    }
}
