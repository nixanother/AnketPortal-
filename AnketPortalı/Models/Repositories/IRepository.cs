namespace AnketPortal.Models.Repositories
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll();

        // Include/ThenInclude ile bağlı tabloları çekmek için sorgu döndürür
        IQueryable<T> Query();

        T? GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        void Save();
    }
}
