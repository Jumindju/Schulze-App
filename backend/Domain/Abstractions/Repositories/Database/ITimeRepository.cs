namespace Domain.Abstractions.Repositories.Database;

public interface ITimeRepository
{
    Task<DateTime> GetCurrentUtcDateAsync();
}
