using System.Text.Json.Serialization;

namespace Severino.Mobile.Models;

public sealed record LoginRequest(
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("password")] string Password);

public sealed record RefreshRequest(
    [property: JsonPropertyName("refreshToken")] string RefreshToken);

public sealed record RegisterClientRequest(
    [property: JsonPropertyName("fullName")] string FullName,
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("password")] string Password,
    [property: JsonPropertyName("phone")] string? Phone,
    [property: JsonPropertyName("taxId")] string? TaxId,
    [property: JsonPropertyName("address")] AddressRequest? Address);

public sealed record RegisterProviderRequest(
    [property: JsonPropertyName("fullName")] string FullName,
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("password")] string Password,
    [property: JsonPropertyName("phone")] string? Phone,
    [property: JsonPropertyName("primaryDocument")] string? PrimaryDocument,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("serviceRadiusKm")] decimal ServiceRadiusKm,
    [property: JsonPropertyName("address")] AddressRequest? Address);

public sealed record AddressRequest(
    [property: JsonPropertyName("street")] string Street,
    [property: JsonPropertyName("number")] string? Number,
    [property: JsonPropertyName("complement")] string? Complement,
    [property: JsonPropertyName("district")] string? District,
    [property: JsonPropertyName("city")] string City,
    [property: JsonPropertyName("state")] string State,
    [property: JsonPropertyName("zipCode")] string ZipCode,
    [property: JsonPropertyName("latitude")] decimal? Latitude,
    [property: JsonPropertyName("longitude")] decimal? Longitude);

public sealed record AuthResponse(
    [property: JsonPropertyName("accessToken")] string AccessToken,
    [property: JsonPropertyName("refreshToken")] string RefreshToken,
    [property: JsonPropertyName("expiresIn")] int ExpiresIn,
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("userId")] ulong UserId,
    [property: JsonPropertyName("fullName")] string FullName);

public sealed record MeResponse(
    [property: JsonPropertyName("id")] ulong Id,
    [property: JsonPropertyName("fullName")] string FullName,
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("phone")] string? Phone,
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("createdAt")] DateTime CreatedAt);
