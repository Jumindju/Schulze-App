using System;

namespace Domain.Abstractions.Services;

public interface ITimeService
{
    Task<DateTime> GetDateTimeAsync();
}
