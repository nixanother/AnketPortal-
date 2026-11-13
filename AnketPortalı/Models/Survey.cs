using System.ComponentModel.DataAnnotations;

namespace AnketPortal.Models
{
    public class Survey
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Anket başlığı zorunludur.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        // string? : açıklama boş bırakılabilir (Nullable açık olduğu için ? şart)
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Bir anketin birden fazla sorusu olur (1:N)
        public List<Question> Questions { get; set; } = new();
    }
}
