using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TicketHub.Catalog.Api;
using TicketHub.Catalog.Api.Middleware;
using TicketHub.Catalog.Application.Common.Behaviors;
using TicketHub.Catalog.Application.Common.Interfaces;
using TicketHub.Catalog.Application.Concerts.Queries.GetConcerts;
using TicketHub.Catalog.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
    config.DocumentName = "v1";
    config.Title = "TicketHub Catalog API v1";
    config.Version = "v1";
});

builder.Services.AddExceptionHandler<FluentValidationExceptionHandler>();
builder.Services.AddProblemDetails();

var applicationLayerAssembly = typeof(GetConcertsQuery).Assembly;
builder.Services.AddMediatR(config => config.RegisterServicesFromAssembly(applicationLayerAssembly));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));

builder.Services.AddValidatorsFromAssembly(applicationLayerAssembly);

builder.Services.AddDbContext<CatalogDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"), 
        o => o.MigrationsHistoryTable("__EFMigrationsHistory", CatalogDbContext.Schema));
});
builder.Services.AddScoped<ICatalogDbContext>(provider => provider.GetRequiredService<CatalogDbContext>());

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("RedisConnection");
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment() || app.Environment.IsLocalDevelopment())
{
    app.UseOpenApi(options =>
    {
        options.Path = "/openapi/{documentName}.json";
    });
    app.MapScalarApiReference(options =>
    {
        options.Layout = ScalarLayout.Classic;
    });
}

app.MapControllers();

// Migrate a database, risky when running in multiple containers. Todo: Make this more robust later.
using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
await db.Database.MigrateAsync();

app.Run();
