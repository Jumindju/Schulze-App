using System;
using Application.Services;
using Domain.Abstractions.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Application;

public static class ApplicationDependencyInjection
{
    extension(IHostApplicationBuilder host)
    {
        public void AddApplicationServices()
        {
            host.Services.AddScoped<ITimeService, TimeService>();
        }
    }
}
