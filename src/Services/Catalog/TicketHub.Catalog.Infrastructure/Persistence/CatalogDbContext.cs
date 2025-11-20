using Microsoft.EntityFrameworkCore;
using TicketHub.Catalog.Application.Common.Interfaces;
using TicketHub.Catalog.Domain.Entities;

namespace TicketHub.Catalog.Infrastructure.Persistence;

public class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options), ICatalogDbContext
{
    public const string Schema = "catalog";

    public DbSet<Concert> Concerts => Set<Concert>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogDbContext).Assembly);
    }
}