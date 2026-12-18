using System;
using Domain.Entities;

namespace Application.Abstractions.Services;

public interface IUserProviderService
{
    Task<User> ResolveAsync(string sub, CancellationToken cancellationToken);
}
