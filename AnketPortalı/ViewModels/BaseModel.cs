using System.ComponentModel.DataAnnotations;

namespace AnketPortal.ViewModels
{
    // ViewModel'lerdeki ortak alanlar (Models/BaseEntity'nin ViewModel karşılığı).
    // SurveyModel gibi ViewModel'ler bu sınıftan türer.
    public class BaseModel
    {
        public int Id { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; }

        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
    }
}
