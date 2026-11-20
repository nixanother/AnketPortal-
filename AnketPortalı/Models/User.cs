using System.ComponentModel.DataAnnotations;

namespace AnketPortal.Models
{
    // Sisteme giris yapan herkes (hem yonetici hem uye) bu tabloda tutulur.
    // Kimin ne oldugunu Role alani belirler: "Admin" veya "Uye".
    public class User : BaseEntity
    {
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        // Duz sifre DEGIL, hash'lenmis hali tutulur
        [Required]
        public string Password { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Role { get; set; } = "Uye";

        // Profil fotografi dosya adi (bos olabilir)
        public string? PhotoUrl { get; set; }

        // Bir kullanicinin birden fazla cevabi olur (1:N)
        public List<Answer> Answers { get; set; } = new();
    }
}
