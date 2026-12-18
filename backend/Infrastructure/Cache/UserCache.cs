using System;
using Application.Abstractions.Cache;
using Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace Infrastructure.Cache;

public class UserCache(IMemoryCache memoryCache) : IUserCache
{
    private static readonly TimeSpan AbsoluteExpirationTime = TimeSpan.FromMinutes(60);
    private static readonly TimeSpan SlidingExpirationTime = TimeSpan.FromMinutes(15);

    public async Task<User?> GetFromCache(string cacheKey, Func<Task<User?>> loadUser, CancellationToken cancellationToken)
    {
        var user = memoryCache.Get<User>(cacheKey);
        if (user is not null)
        {
            return user;
        }

        user = await loadUser();

        if (user is not null)
        {
            await SetInCache(cacheKey, user, cancellationToken);
        }

        return user;
    }

    public Task SetInCache(string cacheKey, User user, CancellationToken cancellationToken)
    {
        memoryCache.Set(cacheKey, user, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = AbsoluteExpirationTime,
            SlidingExpiration = SlidingExpirationTime,
        });

        return Task.CompletedTask;
    }

    public Task RemoveFromCache(string cacheKey, CancellationToken cancellationToken)
    {
        memoryCache.Remove(cacheKey);

        return Task.CompletedTask;
    }
}
