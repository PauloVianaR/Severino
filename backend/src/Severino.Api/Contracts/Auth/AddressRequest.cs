namespace Severino.Api.Contracts.Auth;

public sealed record AddressRequest(
    string Street,
    string? Number,
    string? Complement,
    string? District,
    string City,
    string State,
    string ZipCode,
    decimal? Latitude,
    decimal? Longitude);
