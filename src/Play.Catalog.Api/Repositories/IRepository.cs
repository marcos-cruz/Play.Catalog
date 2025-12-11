using Play.Catalog.Api.Entities;

namespace Play.Catalog.Api.Repositories
{
    public interface IRepository<T> where T : IEntity
    {
        Task<bool> CreateAsync(T entity, CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(T entity, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(T entity, CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<T>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<T> GetAsync(Guid id, CancellationToken cancellationToken = default);
    }
}