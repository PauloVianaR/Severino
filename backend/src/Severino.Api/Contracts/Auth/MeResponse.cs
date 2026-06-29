namespace Severino.Api.Contracts.Auth;

public sealed record MeResponse(
    ulong Id,
    string FullName,
    string Email,
    string? Phone,
    string Role,
    string Status,
    DateTime CreatedAt);
