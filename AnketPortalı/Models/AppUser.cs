using Microsoft.AspNetCore.Identity;

namespace AnketPortal.Models
{
    // ASP.NET Identity'nin hazır kullanıcı sınıfı (IdentityUser) genişletildi.
    // Id, UserName, Email, PasswordHash gibi alanlar IdentityUser'dan gelir,
    // biz sadece projeye özel alanları ekliyoruz.
    // Veritabanında AspNetUsers tablosu olur.
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        // Profil fotoğrafı dosya adı (boş olabilir)
        public string? PhotoUrl { get; set; }

        // Bir kullanıcının birden fazla cevabı olur (1:N)
        public List<Answer> Answers { get; set; } = new();
    }
}
