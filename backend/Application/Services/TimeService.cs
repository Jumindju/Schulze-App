using System;
using Domain.Abstractions.Repositories.Database;
using Domain.Abstractions.Services;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class TimeService(ITimeRepository timeRepository, ILogger<TimeService> logger) : ITimeService
{
    public async Task<DateTime> GetDateTimeAsync()
    {
        var time = await timeRepository.GetCurrentUtcDateAsync();

        logger.LogInformation("Hello from time service");

        return time;
    }
}
