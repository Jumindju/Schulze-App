using Application.Contracts.Users.Database;
using Domain.Entities;

namespace Application.Abstractions.Persistence;

public interface IUserRepository
{
    Task<User?> GetByZitadelId(string zitadelId, CancellationToken cancellationToken);

    Task<User> CreateUser(InsertUser newUser, CancellationToken cancellationToken);
}
