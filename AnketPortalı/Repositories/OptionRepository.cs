using AnketPortal.Models;

namespace AnketPortal.Repositories
{
    // Option (şık) tablosunun repository'si.
    // Şimdilik özel bir işlemi yok; ortak işlemler GenericRepository'den gelir.
    public class OptionRepository : GenericRepository<Option>
    {
        public OptionRepository(AppDbContext context) : base(context)
        {
        }
    }
}
