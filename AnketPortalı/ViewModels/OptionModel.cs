using System.ComponentModel.DataAnnotations;

namespace AnketPortal.ViewModels
{
    // Admin panelinde seçenek (şık) ekleme ve düzenleme için kullanılır.
    // Option <-> OptionModel dönüşümünü AutoMapper yapar (Mapping/MapProfile.cs).
    public class OptionModel : BaseModel
    {
        [Required(ErrorMessage = "Seçenek metni boş olamaz.")]
        [StringLength(200, ErrorMessage = "Seçenek en fazla 200 karakter olabilir.")]
        [Display(Name = "Seçenek Metni")]
        public string Text { get; set; } = string.Empty;

        // Seçeneğin bağlı olduğu soru (FK)
        public int QuestionId { get; set; }
    }
}
