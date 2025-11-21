using MediatR;

namespace TicketHub.Catalog.Application.Concerts.Notifications.ConcertCreated;

public sealed record ConcertCreatedNotification(Guid ConcertId) : INotification;