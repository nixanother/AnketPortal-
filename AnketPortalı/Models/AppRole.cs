using Microsoft.AspNetCore.Identity;

namespace AnketPortal.Models
{
    // ASP.NET Identity rol sınıfı. Veritabanında AspNetRoles tablosu olur.
    // Projede iki temel rol var: "Admin" ve "Uye" (Program.cs'de otomatik oluşturulur).
    public class AppRole : IdentityRole
    {
    }
}
