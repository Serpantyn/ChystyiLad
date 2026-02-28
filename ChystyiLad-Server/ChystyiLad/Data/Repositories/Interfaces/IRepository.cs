using ChystyiLad.Models;

namespace ChystyiLad.Data.Repositories.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        IQueryable<T> GetQueryableNoTracking();

        Task<List<T>> GetAllAsync();

        Task<T> GetByIdAsync(long id);

        void Add(T entity);

        void AddRange(IEnumerable<T> entities);

        void Update(T entity);

        Task DeleteAsync(long id);

        void Remove(T entity);

        Task<bool> IsEntityExistAsync(long id);

        Task<IEnumerable<long>> GetNotExistEntitiesIdsAsync(IEnumerable<long> ids);

        void UpdateRange(IEnumerable<T> entities);

        void RemoveRange(IEnumerable<T> entities);
    }
}
