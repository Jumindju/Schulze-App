using System;
using Dapper;
using Domain.Abstractions.Repositories.Database;
using Infrastructure.Abstraction;

namespace Infrastructure.Repositories.Database;

internal class TimeRepository(IDbConnectionProvider dbConnectionProvider) : ITimeRepository
{
    public async Task<DateTime> GetCurrentUtcDateAsync()
    {
        return await dbConnectionProvider.DatabaseConnection.QuerySingleAsync<DateTime>(Sql.GetTime);
    }

    private static class Sql
    {
        internal const string GetTime = "SELECT now() at time zone 'utc'";
    }
}
