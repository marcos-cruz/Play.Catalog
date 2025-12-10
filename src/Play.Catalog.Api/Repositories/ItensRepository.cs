using MongoDB.Driver;

using Play.Catalog.Api.Entities;

namespace Play.Catalog.Api.Repositories
{
    public class ItensRepository
    {
        private const string _collectionName = "itens";

        private readonly IMongoCollection<Item> _dbCollection;

        private readonly FilterDefinitionBuilder<Item> _filterBuilder = Builders<Item>.Filter;

        public ItensRepository()
        {
            var mongoClient = new MongoClient("mongodb://localhost:27017");

            var database = mongoClient.GetDatabase("Catalog");

            _dbCollection = database.GetCollection<Item>(_collectionName);
        }

        public async Task<IReadOnlyCollection<Item>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbCollection.Find(_filterBuilder.Empty)
                                      .ToListAsync(cancellationToken);
        }

        public async Task<Item> GetAsync(Guid id, CancellationToken cancellationToken = default)
        {
            FilterDefinition<Item> getByIdFilter = _filterBuilder.Eq(entity => entity.Id, id);

            return await _dbCollection.Find(getByIdFilter).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> CreateAsync(Item entity, CancellationToken cancellationToken = default)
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

        public async Task<bool> UpdateAsync(Item entity, CancellationToken cancellationToken = default)
        {
            FilterDefinition<Item> updateFilter = _filterBuilder.Eq(existingEntity => existingEntity.Id, entity.Id);

            var result = await _dbCollection.ReplaceOneAsync(updateFilter, entity, cancellationToken: cancellationToken);

            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(Item entity, CancellationToken cancellationToken = default)
        {
            FilterDefinition<Item> filterDelete = _filterBuilder.Eq(existingEntity => existingEntity.Id, entity.Id);

            var result = await _dbCollection.DeleteOneAsync(filterDelete, cancellationToken: cancellationToken);

            return result.IsAcknowledged && result.DeletedCount > 0;
        }
    }
}