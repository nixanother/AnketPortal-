using Microsoft.EntityFrameworkCore;

namespace AnketPortal.Models.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public void Add(T entity) => _dbSet.Add(entity);

        public void Delete(int id)
        {
            var entity = _dbSet.Find(id);
            if (entity != null) _dbSet.Remove(entity);
        }

        public IEnumerable<T> GetAll() => _dbSet.ToList();

        public IQueryable<T> Query() => _dbSet.AsQueryable();

        public T? GetById(int id) => _dbSet.Find(id);

        public void Update(T entity) => _dbSet.Update(entity);

        public void Save() => _context.SaveChanges();
    }
}
