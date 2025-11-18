using Microsoft.EntityFrameworkCore;
using TicketHub.Catalog.Domain.Entities;

namespace TicketHub.Catalog.Application.Common.Interfaces;

public interface ICatalogDbContext
{
    DbSet<Concert> Concerts { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}