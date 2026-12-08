using AnketPortal.Models;

namespace AnketPortal.Repositories
{
    // User (kullanıcı) tablosuna özel işlemler.
    public class UserRepository : GenericRepository<User>
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        // Girişte: kullanıcı adına göre AKTİF kullanıcıyı bulur (pasif kullanıcı giremez)
        public User? GetActiveByUserName(string userName)
        {
            return Query().FirstOrDefault(u => u.UserName == userName && u.IsActive);
        }

        // Kayıtta: bu kullanıcı adı alınmış mı?
        public bool UserNameExists(string userName)
        {
            return Query().Any(u => u.UserName == userName);
        }

        // Kayıtta: bu e-posta ile kayıtlı hesap var mı?
        public bool EmailExists(string email)
        {
            return Query().Any(u => u.Email == email);
        }
    }
}
