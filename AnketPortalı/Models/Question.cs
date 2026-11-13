using System.ComponentModel.DataAnnotations;

namespace AnketPortal.Models
{
    public class Question
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Soru metni zorunludur.")]
        public string Text { get; set; } = string.Empty;

        // Yabancı anahtar: soru hangi ankete ait
        public int SurveyId { get; set; }
        public Survey? Survey { get; set; }

        // Bir sorunun birden fazla seçeneği olur (1:N)
        public List<Option> Options { get; set; } = new();
    }
}
