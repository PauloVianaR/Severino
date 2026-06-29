namespace Severino.Api.Contracts.Auth;

public sealed record RegisterProviderRequest(
    string FullName,
    string Email,
    string Password,
    string? Phone,
    string? PrimaryDocument,
    string? Description,
    decimal ServiceRadiusKm,
    AddressRequest? Address);
