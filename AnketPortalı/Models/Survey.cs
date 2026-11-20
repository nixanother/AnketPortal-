using System.ComponentModel.DataAnnotations;

namespace AnketPortal.Models
{
    // Id, IsActive, Created, Updated -> BaseEntity'den gelir
    public class Survey : BaseEntity
    {
        [Required(ErrorMessage = "Anket başlığı zorunludur.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        // string? : açıklama boş bırakılabilir
        public string? Description { get; set; }

        // Bir anketin birden fazla sorusu olur (1:N)
        public List<Question> Questions { get; set; } = new();
    }
}
