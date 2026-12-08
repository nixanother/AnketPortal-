using AnketPortal.Models;

namespace AnketPortal.Repositories
{
    // Answer (cevap) tablosuna özel işlemler.
    public class AnswerRepository : GenericRepository<Answer>
    {
        public AnswerRepository(AppDbContext context) : base(context)
        {
        }

        // Bu kullanıcı bu anketi daha önce cevapladı mı?
        // Answer -> Option -> Question -> SurveyId zinciriyle kontrol edilir
        public bool HasAnswered(int surveyId, string userId)
        {
            return Query()
                .Any(a => a.UserId == userId && a.Option!.Question!.SurveyId == surveyId);
        }

        // Sonuç sayfası için: her şıkkı kaç kişinin seçtiği (şık Id'si -> sayı)
        public Dictionary<int, int> GetCountsByOption()
        {
            return Query()
                .GroupBy(a => a.OptionId)
                .Select(g => new { OptionId = g.Key, Count = g.Count() })
                .ToDictionary(x => x.OptionId, x => x.Count);
        }
    }
}
