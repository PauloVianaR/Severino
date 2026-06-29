namespace Severino.Api.Contracts.Profile;

public sealed record ProfileResponse(
    ulong UserId,
    string FullName,
    string Email,
    string? Phone,
    string Role,
    string Status,
    string? TaxId,
    DateOnly? BirthDate,
    string? PrimaryDocument,
    string? Description,
    decimal? Latitude,
    decimal? Longitude,
    decimal? RadiusKm,
    decimal? DefaultServiceRadiusKm,
    decimal? AverageRating,
    int? TotalReviews,
    DateTime CreatedAt);
