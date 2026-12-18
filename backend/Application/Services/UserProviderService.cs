using System.Security.Claims;
using Application.Abstractions.Cache;
using Application.Abstractions.Persistence;
using Application.Abstractions.Services;
using Application.Contracts.Users.Database;
using Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace Application.Services;

public class UserProviderService(
    IUserRepository userRepository,
    IUserCache userCache,
    IHttpContextAccessor httpContextAccessor
) : IUserProviderService
{
    public async Task<User> ResolveAsync(string sub, CancellationToken cancellationToken)
    {
        var cacheKey = $"user_sub_{sub}";

        var userInCache = await userCache.GetFromCache(cacheKey, () => userRepository.GetByZitadelId(sub, cancellationToken), cancellationToken);
        if (userInCache is not null)
        {
            return userInCache;
        }

        var claims = httpContextAccessor.HttpContext?.User?.Claims;
        if (claims is null)
        {
            throw new InvalidOperationException("Can not acccess user claims");
        }

        var firstName = GetClaimValue(claims, "given_name", ClaimTypes.GivenName);
        var lastName = GetClaimValue(claims, "family_name", ClaimTypes.Surname);
        var email = GetClaimValue(claims, "email", ClaimTypes.Email);

        if (
            string.IsNullOrEmpty(firstName) ||
            string.IsNullOrEmpty(lastName) ||
            string.IsNullOrEmpty(email)
        )
        {
            throw new InvalidOperationException("Token does not contain required claims");
        }

        var language = GetClaimValue(claims, "locale");

        var newUserData = new InsertUser(
            ZitadelId: sub,
            FirstName: firstName,
            LastName: lastName,
            Email: email,
            Language: string.IsNullOrWhiteSpace(language) ? "de-DE" : language,
            ProfilePictureUrl: null
        );

        return await userRepository.CreateUser(newUserData, cancellationToken);
    }

    private static string? GetClaimValue(
        IEnumerable<Claim> claims,
        string claimType,
        string? mappedClaimType = null
    )
    {
        return claims.FirstOrDefault(claim =>
            claim.Type == claimType || (mappedClaimType is not null && claim.Type == mappedClaimType)
        )?.Value;
    }
}
