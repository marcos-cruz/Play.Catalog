using Play.Catalog.Api.Entities;

namespace Play.Catalog.Api.Repositories
{
    public interface IItensRepository
    {
        Task<bool> CreateAsync(Item entity, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(Item entity, CancellationToken cancellationToken = default);
        Task<IReadOnlyCollection<Item>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Item> GetAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(Item entity, CancellationToken cancellationToken = default);
    }
}