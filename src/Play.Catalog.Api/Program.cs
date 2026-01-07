using Play.Catalog.Api;
using Play.Catalog.Api.Entities;
using Play.Catalog.Contracts;
using Play.Common.Identity;
using Play.Common.MassTransit.Extensions;
using Play.Common.Repositories.Extensions;

var builder = WebApplication.CreateBuilder(args);
const string AllowedOriginSetting = "AllowedOrigin";

// Add services to the container.

builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
});

builder.Services.AddControllers(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;
});

builder.Services.AddMongoDb()
                .AddMongoRepository<Item>("itens")
                .AddMassTransitWithRabbitMQ()
                .AddJwtBearerAuthentication();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(Policies.Read, policy =>
    {
        policy.RequireRole("Admin");
        policy.RequireClaim("scope", "catalog.readaccess", "catalog.fullaccess");
    });

    options.AddPolicy(Policies.Write, policy =>
    {
        policy.RequireRole("Admin");
        policy.RequireClaim("scope", "catalog.writeaccess", "catalog.fullaccess");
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

    var allowedOriginSettings = builder.Configuration.GetSection(AllowedOriginSetting)
                                                     .Get<string[]>();

    if (allowedOriginSettings != null && allowedOriginSettings.Length > 0)
    {
        app.UseCors(builder =>
        {
            builder.WithOrigins(allowedOriginSettings)
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
    }
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
