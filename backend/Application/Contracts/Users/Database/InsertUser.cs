using Domain.Enums;

namespace Application.Contracts.Users.Database;

public record InsertUser(
    string ZitadelId,
    string FirstName,
    string LastName,
    string Email,
    string Language,
    string? ProfilePictureUrl
);