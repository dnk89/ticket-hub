using MediatR;
using Microsoft.EntityFrameworkCore;
using TicketHub.Catalog.Application.Common.Interfaces;
using TicketHub.Catalog.Domain.Entities;

namespace TicketHub.Catalog.Application.Concerts.Queries.GetConcert;

public sealed record GetConcertQuery(Guid Id) : IRequest<Concert?>;

public sealed class GetConcertQueryHandler(ICatalogDbContext context) : IRequestHandler<GetConcertQuery, Concert?>
{
    public async Task<Concert?> Handle(GetConcertQuery request, CancellationToken cancellationToken)
    {
        var contract = await context.Concerts.FindAsync([request.Id], cancellationToken);

        return contract;
    }
}