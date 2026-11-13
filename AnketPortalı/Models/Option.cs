using System.ComponentModel.DataAnnotations;

namespace AnketPortal.Models
{
    public class Option
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Seçenek metni zorunludur.")]
        public string Text { get; set; } = string.Empty;

        // Yabancı anahtar: seçenek hangi soruya ait
        public int QuestionId { get; set; }
        public Question? Question { get; set; }

        // Bu seçeneği işaretleyen cevaplar
        public List<Answer> Answers { get; set; } = new();
    }
}
