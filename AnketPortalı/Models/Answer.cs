namespace AnketPortal.Models
{
    // "Hangi kullanıcı, hangi seçeneği işaretledi" bilgisini tutar.
    // Cevap tarihi BaseEntity'deki Created alanıdır.
    public class Answer : BaseEntity
    {
        // Yabancı anahtar: işaretlenen seçenek
        public int OptionId { get; set; }
        public Option? Option { get; set; }

        // Yabancı anahtar: cevabı veren kullanıcı
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
