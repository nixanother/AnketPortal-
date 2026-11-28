namespace AnketPortal.ViewModels
{
    // AJAX isteklerine dönülen standart cevap (JSON olarak gider).
    // Örnek: { "status": true, "message": "Soru eklendi.", "id": 15 }
    public class ResultModel
    {
        public bool Status { get; set; }              // İşlem başarılı mı?
        public string Message { get; set; } = "";     // Kullanıcıya gösterilecek mesaj
        public int Id { get; set; }                   // Yeni eklenen kaydın Id'si (ekleme işlemlerinde)
    }
}
