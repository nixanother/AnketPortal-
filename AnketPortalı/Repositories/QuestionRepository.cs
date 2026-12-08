using AnketPortal.Models;

namespace AnketPortal.Repositories
{
    // Question (soru) tablosunun repository'si.
    // Şimdilik özel bir işlemi yok; ortak işlemler GenericRepository'den gelir.
    public class QuestionRepository : GenericRepository<Question>
    {
        public QuestionRepository(AppDbContext context) : base(context)
        {
        }
    }
}
