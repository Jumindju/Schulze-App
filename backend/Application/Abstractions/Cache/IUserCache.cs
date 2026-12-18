using Domain.Entities;

namespace Application.Abstractions.Cache;

public interface IUserCache
{
    Task<User?> GetFromCache(string cacheKey, Func<Task<User?>> loadUser);
    Task SetInCache(string cacheKey, User user);
    Task RemoveFromCache(string cacheKey);
}