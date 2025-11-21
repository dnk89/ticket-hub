using System.Text;
using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using TicketHub.Catalog.Application.Common.Attributes;

namespace TicketHub.Catalog.Application.Common.Behaviors;

public class CachingBehavior<TRequest, TResponse>(
    IDistributedCache cache,
    ILogger<CachingBehavior<TRequest, TResponse>> logger
    ) : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var cacheAttr = typeof(TRequest).GetCustomAttributes(typeof(CachedAttribute), false).FirstOrDefault() as CachedAttribute;
        
        if (cacheAttr is null) 
            return await next(cancellationToken);

        var cachedResponse = await cache.GetAsync(cacheAttr.Key, cancellationToken);
        if (cachedResponse is not null)
        {
            logger.LogInformation("Fetched from cache: {CacheKey}", cacheAttr.Key);
            var serialized = Encoding.UTF8.GetString(cachedResponse);
            var deserialized = JsonSerializer.Deserialize<TResponse>(serialized);
            if (deserialized is not null)
                return deserialized;
            logger.LogWarning("Cached response was not deserialized correctly: {CacheKey}", cacheAttr.Key);
        }

        var response = await next(cancellationToken);

        if (response is not null)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(cacheAttr.ExpireInSeconds)
            };
            var serialized = JsonSerializer.Serialize(response);
            await cache.SetAsync(cacheAttr.Key, Encoding.UTF8.GetBytes(serialized), options, cancellationToken);
        }
        
        return response;
    }
}