using Application.Common.Interfaces;
using Aurora.Cache.Services;
using MediatR;

namespace Application.Common.Behaviors;

public class CachingBehavior<TRequest, TResponse>(ICacheService cache)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICacheableQuery<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        return await cache.GetOrSetAsync(
            request.CacheKey,
            async () => await next(),
            request.Expiration,
            cancellationToken
        );
    }
}

