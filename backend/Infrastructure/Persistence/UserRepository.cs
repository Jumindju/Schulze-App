using System;
using Application.Abstractions.Persistence;
using Application.Contracts.Users.Database;
using Dapper;
using Domain.Entities;
using Infrastructure.Abstraction;

namespace Infrastructure.Persistence;

public class UserRepository(IDbConnectionProvider dbConnectionProvider) : IUserRepository
{
    public Task<User?> GetByZitadelId(string zitadelId, CancellationToken cancellationToken)
    {
        var parameter = new
        {
            zitadelId
        };

        using var connection = dbConnectionProvider.GetConnection();

        return connection.QueryFirstOrDefaultAsync<User>(new CommandDefinition(
            Sql.SelectByZitadelId,
            parameter,
            cancellationToken: cancellationToken
        ));
    }

    public async Task<User> CreateUser(InsertUser newUser, CancellationToken cancellationToken)
    {
        var insertParameter = new
        {
            newUser.ZitadelId,
            newUser.FirstName,
            newUser.LastName,
            newUser.Email,
            newUser.Language,
            newUser.ProfilePictureUrl
        };

        using var connection = dbConnectionProvider.GetConnection();
        using var transaction = connection.BeginTransaction();

        var createdId = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            Sql.Insert,
            insertParameter,
            transaction,
            cancellationToken: cancellationToken
        ));

        var queryParameter = new
        {
            id = createdId,
        };

        var createdUser = await connection.QuerySingleAsync<User>(new CommandDefinition(
            Sql.SelectById,
            queryParameter,
            transaction,
            cancellationToken: cancellationToken
        ));

        transaction.Commit();

        return createdUser;
    }

    private static class Sql
    {
        private const string BaseSelect =
            """
            SELECT
                id,
                zitadel_id,
                first_name,
                last_name,
                email,
                palette,
                language,
                profile_picture_url,
                created_at,
                updated_at,
                synced_at,
                deleted_at
            FROM
                app_user
            """;

        internal const string SelectById =
            $"""
            {BaseSelect}
            WHERE
                [id] = :id
            """;

        internal const string SelectByZitadelId =
            $"""
            {BaseSelect}
            WHERE
                [zitadel_id] = :zitadelId
            """;

        internal const string Insert =
            """
            INSERT INTO app_user
            (
                zitadel_id,
                first_name,
                last_name,
                email,
                language,
                profile_picture_url
            )
            VALUES
            (
                @zitadelId,
                @firstName,
                @lastName,
                @email,
                @language,
                @profilePictureUrl
            )
            """;
    }
}
