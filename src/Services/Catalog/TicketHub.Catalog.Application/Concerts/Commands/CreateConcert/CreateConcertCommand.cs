using MediatR;

namespace TicketHub.Catalog.Application.Concerts.Commands.CreateConcert;

public sealed record CreateConcertCommand(
    string Name,
    DateTime StartTime,
    string Description,
    string Venue,
    decimal TicketPrice) : IRequest<Guid>;