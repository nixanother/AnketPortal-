namespace AnketPortal.Models
{
    // Bir kişinin bir soruda seçtiği seçeneği tutar (sonuçlar buradan sayılır)
    public class Answer
    {
        public int Id { get; set; }

        public int OptionId { get; set; }
        public Option? Option { get; set; }

        public DateTime SubmittedDate { get; set; } = DateTime.Now;
    }
}
