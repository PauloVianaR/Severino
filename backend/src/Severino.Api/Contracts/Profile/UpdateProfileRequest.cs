namespace Severino.Api.Contracts.Profile;

public sealed record UpdateProfileRequest(
    string FullName,
    string? Phone,
    string? TaxId,
    DateOnly? BirthDate,
    string? PrimaryDocument,
    string? Description,
    decimal? Latitude,
    decimal? Longitude,
    decimal? RadiusKm,
    decimal? DefaultServiceRadiusKm);
