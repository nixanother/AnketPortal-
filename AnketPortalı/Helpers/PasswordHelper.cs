using System.Security.Cryptography;
using System.Text;

namespace AnketPortal.Helpers
{
    // Şifreyi MD5 + salt ile hash'ler. Veritabanına düz şifre yazılmaz.
    // Salt değeri appsettings.json içindeki "AppSettings:MD5Salt" alanından gelir.
    public static class PasswordHelper
    {
        // Örnek: şifre "123", salt "Ank3t!P0rtal_2026"
        //   -> "123Ank3t!P0rtal_2026" metninin MD5'i alınır
        //   -> 32 karakterlik bir hash çıkar: "A1B2C3..." gibi
        public static string Hash(string password, string salt)
        {
            string saltedPassword = password + salt;                      // pass + salt
            byte[] bytes = Encoding.UTF8.GetBytes(saltedPassword);        // metni byte dizisine çevir
            byte[] hashBytes = MD5.HashData(bytes);                       // MD5 hesapla (16 byte)
            return Convert.ToHexString(hashBytes);                        // 32 karakterlik hex metne çevir
        }

        // Girişte: kullanıcının yazdığı şifre aynı yöntemle hash'lenir
        // ve veritabanındaki hash ile karşılaştırılır.
        public static bool Verify(string password, string salt, string storedHash)
        {
            return Hash(password, salt) == storedHash;
        }
    }
}
