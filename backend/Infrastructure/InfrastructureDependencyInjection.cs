using Domain.Abstractions.Repositories.Database;
using Infrastructure.Abstraction;
using Infrastructure.Core;
using Infrastructure.Repositories.Database;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure;

public static class InfrastructureDependencyInjection
{
    extension(IHostApplicationBuilder host)
    {
        public void AddInfrastructureServices()
        {
            host.Services.AddSingleton<IDbConnectionProvider, DbConnectionProvider>();

            host.Services.AddScoped<ITimeRepository, TimeRepository>();
        }
    }
}
