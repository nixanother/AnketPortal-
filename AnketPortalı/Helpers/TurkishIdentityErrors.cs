using Microsoft.AspNetCore.Identity;

namespace AnketPortal.Helpers
{
    // Identity'nin İngilizce hata mesajlarını Türkçe yapar
    // (Program.cs'de AddErrorDescriber ile kaydedilir).
    public class TurkishIdentityErrors : IdentityErrorDescriber
    {
        public override IdentityError DuplicateUserName(string userName)
            => new() { Code = nameof(DuplicateUserName), Description = $"'{userName}' kullanıcı adı alınmış." };

        public override IdentityError DuplicateEmail(string email)
            => new() { Code = nameof(DuplicateEmail), Description = $"'{email}' ile kayıtlı bir hesap var." };

        public override IdentityError InvalidUserName(string? userName)
            => new() { Code = nameof(InvalidUserName), Description = "Kullanıcı adında sadece harf ve rakam kullanılabilir (Türkçe karakter olmadan)." };

        public override IdentityError PasswordTooShort(int length)
            => new() { Code = nameof(PasswordTooShort), Description = $"Şifre en az {length} karakter olmalıdır." };

        public override IdentityError PasswordRequiresDigit()
            => new() { Code = nameof(PasswordRequiresDigit), Description = "Şifrede en az bir rakam (0-9) olmalıdır." };

        public override IdentityError PasswordRequiresLower()
            => new() { Code = nameof(PasswordRequiresLower), Description = "Şifrede en az bir küçük harf (a-z) olmalıdır." };

        public override IdentityError PasswordRequiresUpper()
            => new() { Code = nameof(PasswordRequiresUpper), Description = "Şifrede en az bir büyük harf (A-Z) olmalıdır." };

        public override IdentityError PasswordMismatch()
            => new() { Code = nameof(PasswordMismatch), Description = "Mevcut şifre hatalı." };

        public override IdentityError InvalidEmail(string? email)
            => new() { Code = nameof(InvalidEmail), Description = $"'{email}' geçerli bir e-posta adresi değil." };

        public override IdentityError DuplicateRoleName(string role)
            => new() { Code = nameof(DuplicateRoleName), Description = $"'{role}' rolü zaten var." };
    }
}
