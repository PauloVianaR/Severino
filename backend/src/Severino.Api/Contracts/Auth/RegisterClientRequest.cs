namespace Severino.Api.Contracts.Auth;

public sealed record RegisterClientRequest(
    string FullName,
    string Email,
    string Password,
    string? Phone,
    string? TaxId,
    AddressRequest? Address);
