using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

using Play.Catalog.Api.Entities;

using Play.Catalog.Api.Repositories;

using Play.Catalog.Api.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;
});

BsonSerializer.TryRegisterSerializer(new GuidSerializer(MongoDB.Bson.BsonType.String));
BsonSerializer.TryRegisterSerializer(new DateTimeSerializer(MongoDB.Bson.BsonType.String));
BsonSerializer.TryRegisterSerializer(new DateTimeOffsetSerializer(MongoDB.Bson.BsonType.String));
BsonSerializer.TryRegisterSerializer(new DecimalSerializer(MongoDB.Bson.BsonType.String));

var serviceSettings = builder.Configuration.GetSection(nameof(ServiceSettings)).Get<ServiceSettings>();
if (serviceSettings is null)
{
    throw new InvalidOperationException($"No '{nameof(ServiceSettings)}' section found in configuration.");
}

var mongoDbSettings = builder.Configuration.GetSection(nameof(MongoDbSettings)).Get<MongoDbSettings>();
if (mongoDbSettings is null)
{
    throw new InvalidOperationException($"No '{nameof(MongoDbSettings)}' section found in configuration.");
}

builder.Services.AddSingleton(options =>
{
    var mongoClient = new MongoClient(mongoDbSettings.ConnectionString);

    return mongoClient.GetDatabase(serviceSettings.ServiceName);
});

builder.Services.AddSingleton<IRepository<Item>>(serviceProvider =>
{
    var database = serviceProvider.GetService<IMongoDatabase>();
    if (database is null)
    {
        throw new InvalidOperationException($"No '{nameof(IMongoDatabase)}' service found in service provider.");
    }

    return new MongoRepository<Item>(database, "itens");
});


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
