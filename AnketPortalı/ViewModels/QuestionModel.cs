using System.ComponentModel.DataAnnotations;

namespace AnketPortal.ViewModels
{
    // Admin panelinde soru ekleme ve düzenleme için kullanılır.
    // Question <-> QuestionModel dönüşümünü AutoMapper yapar (Mapping/MapProfile.cs).
    public class QuestionModel : BaseModel
    {
        [Required(ErrorMessage = "Soru metni boş olamaz.")]
        [StringLength(500, ErrorMessage = "Soru en fazla 500 karakter olabilir.")]
        [Display(Name = "Soru Metni")]
        public string Text { get; set; } = string.Empty;

        // Sorunun bağlı olduğu anket (FK)
        public int SurveyId { get; set; }

        // Sorunun seçenekleri
        public List<OptionModel> Options { get; set; } = new();
    }
}
