using System;
using System.Data;
using Infrastructure.Abstraction;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Infrastructure.Core;

public class DbConnectionProvider : IDbConnectionProvider
{
    private readonly IDbConnection _dbConnection;

    public DbConnectionProvider(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PostgreSQL");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("PostgreSQL connection string not provided");
        }

        Console.WriteLine(connectionString);
        _dbConnection = new NpgsqlConnection(connectionString);
    }

    public IDbConnection DatabaseConnection => _dbConnection;
}
