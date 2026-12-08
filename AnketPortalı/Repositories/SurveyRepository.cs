using AnketPortal.Models;
using Microsoft.EntityFrameworkCore;

namespace AnketPortal.Repositories
{
    // Survey (anket) tablosuna özel işlemler.
    // Ekle, sil, güncelle, getir gibi ortak işler GenericRepository'den miras gelir.
    public class SurveyRepository : GenericRepository<Survey>
    {
        public SurveyRepository(AppDbContext context) : base(context)
        {
        }

        // Anketi soruları ve şıklarıyla birlikte getirir
        public Survey? GetWithDetails(int id)
        {
            return Query()
                .Include(s => s.Questions)
                    .ThenInclude(q => q.Options)
                .FirstOrDefault(s => s.Id == id);
        }

        // Sitede listelenecek aktif anketler (en yeni en üstte)
        public List<Survey> GetActiveSurveys()
        {
            return Query()
                .Where(s => s.IsActive)
                .OrderByDescending(s => s.Created)
                .ToList();
        }

        // Yönetim panelindeki "Son Eklenen Anketler" listesi
        public List<Survey> GetLatest(int count)
        {
            return Query()
                .OrderByDescending(s => s.Created)
                .Take(count)
                .ToList();
        }
    }
}
