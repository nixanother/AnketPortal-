namespace AnketPortal.Models
{
    // Tum tablolarda ortak olan alanlar burada bir kez tanimlanir.
    // Survey, Question, Option, Answer ve User bu siniftan turer (": BaseEntity").
    public class BaseEntity
    {
        public int Id { get; set; }                 // Primary key (birincil anahtar)
        public bool IsActive { get; set; } = true;  // Kayit aktif mi? (silmeden gizlemek icin)
        public DateTime Created { get; set; }       // Ne zaman eklendi (AppDbContext otomatik doldurur)
        public DateTime Updated { get; set; }       // En son ne zaman degisti (AppDbContext otomatik doldurur)
    }
}
