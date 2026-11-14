using System.ComponentModel.DataAnnotations;

namespace AnketPortal.ViewModels
{
    // Admin panelinde anket ekleme ve düzenleme formu için kullanılır
    public class SurveyFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Anket başlığı zorunludur.")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
        [Display(Name = "Anket Başlığı")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
