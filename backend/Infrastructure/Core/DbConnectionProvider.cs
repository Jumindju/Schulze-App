using System;
using System.Data;
using Infrastructure.Abstraction;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Infrastructure.Core;

public class DbConnectionProvider : IDbConnectionProvider
{
    private readonly string _connectionString;

    public DbConnectionProvider(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PostgreSQL");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("PostgreSQL connection string not provided");
        }

        _connectionString = connectionString;
    }

    public IDbConnection GetConnection()
      => new NpgsqlConnection(_connectionString);
}
