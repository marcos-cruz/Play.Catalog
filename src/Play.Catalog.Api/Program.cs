using MassTransit;

using Play.Catalog.Api.Entities;
using Play.Catalog.Api.Settings;
using Play.Common.Repositories.Extensions;
using Play.Common.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;
});

builder.Services.AddMongoDb()
                .AddMongoRepository<Item>("itens");

var rabbitMQSettings = builder.Configuration.GetSection(nameof(RabbitMQSettings)).Get<RabbitMQSettings>();
if (rabbitMQSettings is null)
{
    throw new InvalidOperationException($"No '{nameof(RabbitMQSettings)}' section found in configuration.");
}

var serviceSettings = builder.Configuration.GetSection(nameof(ServiceSettings)).Get<ServiceSettings>();
if (serviceSettings is null)
{
    throw new InvalidOperationException($"No '{nameof(ServiceSettings)}' section found in configuration.");
}

builder.Services.AddMassTransit(options =>
{
    options.UsingRabbitMq((context, configurator) =>
    {
        configurator.Host(rabbitMQSettings.Host);
        configurator.ConfigureEndpoints(context, new KebabCaseEndpointNameFormatter(serviceSettings.ServiceName, false));
    });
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
