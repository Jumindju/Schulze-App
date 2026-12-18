using Application.Abstractions.Cache;
using Application.Abstractions.Persistence;
using Infrastructure.Abstraction;
using Infrastructure.Cache;
using Infrastructure.Core;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure;

public static class InfrastructureDependencyInjection
{
    extension(IHostApplicationBuilder host)
    {
        public void AddInfrastructureServices()
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            // Core
            host.Services.AddMemoryCache();
            host.Services.AddSingleton<IDbConnectionProvider, DbConnectionProvider>();

            // Cache services
            host.Services.AddScoped<IUserCache, UserCache>();

            // Repositories
            host.Services.AddScoped<IUserRepository, UserRepository>();
        }
    }
}
