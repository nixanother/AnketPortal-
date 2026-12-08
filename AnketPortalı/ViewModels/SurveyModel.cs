using System.ComponentModel.DataAnnotations;

namespace AnketPortal.ViewModels
{
    // Admin panelinde anket ekleme ve düzenleme formunda kullanılır.
    // View'a doğrudan veritabanı sınıfı (Survey) değil, bu ViewModel gönderilir.
    // Survey <-> SurveyModel dönüşümünü AutoMapper yapar (Mapping/MapProfile.cs).
    public class SurveyModel : BaseModel
    {
        [Required(ErrorMessage = "Anket başlığı zorunludur.")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
        [Display(Name = "Anket Başlığı")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        // Anketin soruları (detay, katılım ve sonuç sayfalarında kullanılır)
        public List<QuestionModel> Questions { get; set; } = new();
    }
}
