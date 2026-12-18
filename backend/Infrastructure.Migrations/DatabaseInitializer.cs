using System;
using DbUp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Migrations;

public class DatabaseInitializer
{
    private readonly string _connectionString;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(IConfiguration configuration, ILogger<DatabaseInitializer> logger)
    {
        var connectionString = configuration.GetConnectionString("PostgreSQL");
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new ArgumentException("PostgreSQL connection string not defined");
        }

        _connectionString = connectionString;
        _logger = logger;
    }

    public void Initialize()
    {
        EnsureDatabase.For.PostgresqlDatabase(_connectionString);

        var upgrader = DeployChanges.To.PostgresqlDatabase(_connectionString)
        .WithTransactionPerScript()
        .WithScriptsEmbeddedInAssembly(typeof(DatabaseInitializer).Assembly)
        .LogToConsole()
        .Build();

        if (!upgrader.IsUpgradeRequired())
        {
            _logger.LogDebug("No database migration required");
            return;
        }

        var result = upgrader.PerformUpgrade();
        if (result.Successful)
        {
            _logger.LogInformation("Database migration ran successfully");
            return;
        }

        _logger.LogError("Error while performing database migration. Error script: {ErrorScript}; Error: {ErrorName}", result.ErrorScript, result.Error);
        throw new InvalidOperationException("Could not perform migration");
    }
}
