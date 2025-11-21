using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using TicketHub.Catalog.Application.Concerts.Queries.GetConcerts;

namespace TicketHub.Catalog.Application.Concerts.Notifications.ConcertCreated;

public class ConcertCreatedNotificationHandler(
    IDistributedCache cache,
    ILogger<ConcertCreatedNotificationHandler> logger) : INotificationHandler<ConcertCreatedNotification>
{
    public async Task Handle(ConcertCreatedNotification notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Concert created. Evicting '{CacheKey}' cache.", GetConcertsQuery.CacheKey);
        
        await cache.RemoveAsync(GetConcertsQuery.CacheKey, cancellationToken);
    }
}