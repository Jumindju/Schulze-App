using Domain.Enums;

namespace Domain.Entities;

public record User(
    int Id,
    string ZitadelId,
    string FirstName,
    string LastName,
    string Email,
    ThemePalette Palette,
    string Language,
    string? ProfilePictureUrl,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? SyncedAt
);
