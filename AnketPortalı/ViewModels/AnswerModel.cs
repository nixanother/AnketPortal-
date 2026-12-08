namespace AnketPortal.ViewModels
{
    // Üyenin ankete verdiği bir cevap: hangi kullanıcı, hangi seçeneği işaretledi.
    // Answer <-> AnswerModel dönüşümünü AutoMapper yapar (Mapping/MapProfile.cs).
    public class AnswerModel : BaseModel
    {
        public int OptionId { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}
