using Domain.Entities;

namespace Application.Abstractions.Cache;

public interface IUserCache
{
    Task<User?> GetFromCache(string cacheKey, Func<Task<User?>> loadUser, CancellationToken cancellationToken);
    Task SetInCache(string cacheKey, User user, CancellationToken cancellationToken);
    Task RemoveFromCache(string cacheKey, CancellationToken cancellationToken);
}