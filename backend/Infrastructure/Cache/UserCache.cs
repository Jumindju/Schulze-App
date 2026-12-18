using System;
using Application.Abstractions.Cache;
using Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace Infrastructure.Cache;

public class UserCache(IMemoryCache memoryCache) : IUserCache
{
    public async Task<User?> GetFromCache(string cacheKey, Func<Task<User?>> loadUser)
    {
        var user = memoryCache.Get<User>(cacheKey);
        if (user is not null)
        {
            return user;
        }

        user = await loadUser();

        return user;
    }

    public Task SetInCache(string cacheKey, User user)
    {
        memoryCache.Set(cacheKey, user);

        return Task.CompletedTask;
    }

    public Task RemoveFromCache(string cacheKey)
    {
        memoryCache.Remove(cacheKey);

        return Task.CompletedTask;
    }
}
