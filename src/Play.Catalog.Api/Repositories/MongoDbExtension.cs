using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

using Play.Catalog.Api.Entities;

using Play.Catalog.Api.Settings;

namespace Play.Catalog.Api.Repositories
{
    public static class MongoDbExtension
    {
        public static IServiceCollection AddMongoDb(this IServiceCollection services)
        {
            AddMongoDbSerializers();

            services.AddSingleton(serviceProvider =>
            {
                var configuration = serviceProvider.GetRequiredService<IConfiguration>();
                if (configuration is null)
                {
                    throw new InvalidOperationException($"No '{nameof(IConfiguration)}' service found in service provider.");
                }

                var serviceSettings = configuration.GetSection(nameof(ServiceSettings)).Get<ServiceSettings>();
                if (serviceSettings is null)
                {
                    throw new InvalidOperationException($"No '{nameof(ServiceSettings)}' section found in configuration.");
                }

                var mongoDbSettings = configuration.GetSection(nameof(MongoDbSettings)).Get<MongoDbSettings>();
                if (mongoDbSettings is null)
                {
                    throw new InvalidOperationException($"No '{nameof(MongoDbSettings)}' section found in configuration.");
                }

                var mongoClient = new MongoClient(mongoDbSettings.ConnectionString);

                return mongoClient.GetDatabase(serviceSettings.ServiceName);
            });

            return services;
        }

        public static IServiceCollection AddMongoRepository<T>(this IServiceCollection services, string collectionName) where T : IEntity
        {
            services.AddSingleton<IRepository<T>>(serviceProvider =>
            {
                var database = serviceProvider.GetRequiredService<IMongoDatabase>();
                if (database is null)
                {
                    throw new InvalidOperationException($"No '{nameof(IMongoDatabase)}' service found in service provider.");
                }

                return new MongoRepository<T>(database, collectionName);
            });

            return services;
        }


        private static void AddMongoDbSerializers()
        {
            BsonSerializer.TryRegisterSerializer(new GuidSerializer(MongoDB.Bson.BsonType.String));
            BsonSerializer.TryRegisterSerializer(new DateTimeSerializer(MongoDB.Bson.BsonType.String));
            BsonSerializer.TryRegisterSerializer(new DateTimeOffsetSerializer(MongoDB.Bson.BsonType.String));
            BsonSerializer.TryRegisterSerializer(new DecimalSerializer(MongoDB.Bson.BsonType.String));
        }

    }
}