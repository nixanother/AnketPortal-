namespace AnketPortal.Models
{
    // "Hangi kullanıcı, hangi seçeneği işaretledi" bilgisini tutar.
    // Cevap tarihi BaseEntity'deki Created alanıdır.
    public class Answer : BaseEntity
    {
        // Yabancı anahtar: işaretlenen seçenek
        public int OptionId { get; set; }
        public Option? Option { get; set; }

        // Yabancı anahtar: cevabı veren kullanıcı.
        // Identity'de kullanıcı Id'si string (Guid) olduğu için UserId de string.
        public string UserId { get; set; } = string.Empty;
        public AppUser? User { get; set; }
    }
}
