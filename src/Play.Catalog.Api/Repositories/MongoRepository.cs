using MongoDB.Driver;

using Play.Catalog.Api.Entities;

namespace Play.Catalog.Api.Repositories
{
    public class MongoRepository<T> : IRepository<T> where T : IEntity
    {
        private readonly IMongoCollection<T> _dbCollection;

        private readonly FilterDefinitionBuilder<T> _filterBuilder = Builders<T>.Filter;

        public MongoRepository(IMongoDatabase database, string collectionName)
        {
            _dbCollection = database.GetCollection<T>(collectionName);
        }

        public async Task<bool> CreateAsync(T entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _dbCollection.InsertOneAsync(entity, cancellationToken: cancellationToken);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            FilterDefinition<T> updateFilter = _filterBuilder.Eq(existingEntity => existingEntity.Id, entity.Id);

            var result = await _dbCollection.ReplaceOneAsync(updateFilter, entity, cancellationToken: cancellationToken);

            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(T entity, CancellationToken cancellationToken = default)
        {
            FilterDefinition<T> filterDelete = _filterBuilder.Eq(existingEntity => existingEntity.Id, entity.Id);

            var result = await _dbCollection.DeleteOneAsync(filterDelete, cancellationToken: cancellationToken);

            return result.IsAcknowledged && result.DeletedCount > 0;
        }

        public async Task<IReadOnlyCollection<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbCollection.Find(_filterBuilder.Empty)
                                      .ToListAsync(cancellationToken);
        }

        public async Task<T> GetAsync(Guid id, CancellationToken cancellationToken = default)
        {
            FilterDefinition<T> getByIdFilter = _filterBuilder.Eq(entity => entity.Id, id);

            return await _dbCollection.Find(getByIdFilter).FirstOrDefaultAsync(cancellationToken);
        }
    }
}