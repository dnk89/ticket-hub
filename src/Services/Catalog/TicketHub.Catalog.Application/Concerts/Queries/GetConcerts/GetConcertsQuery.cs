using MediatR;
using Microsoft.EntityFrameworkCore;
using TicketHub.Catalog.Application.Common.Attributes;
using TicketHub.Catalog.Application.Common.Interfaces;
using TicketHub.Catalog.Domain.Entities;

namespace TicketHub.Catalog.Application.Concerts.Queries.GetConcerts;

[Cached(key: CacheKey)]
public record GetConcertsQuery : IRequest<IEnumerable<Concert>>
{
    internal const string CacheKey = "concerts-all";
};

public class GetConcertsQueryHandler(ICatalogDbContext context) : IRequestHandler<GetConcertsQuery, IEnumerable<Concert>>
{
    public async Task<IEnumerable<Concert>> Handle(GetConcertsQuery request, CancellationToken cancellationToken)
    {
        return await context.Concerts.AsNoTracking()
            .OrderBy(c => c.StartTime)
            .ToListAsync(cancellationToken);
    }
}