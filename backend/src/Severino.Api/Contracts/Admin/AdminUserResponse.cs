namespace Severino.Api.Contracts.Admin;

public sealed record AdminUserResponse(
    ulong Id,
    string FullName,
    string Email,
    string? Phone,
    string Role,
    string Status,
    DateTime? LastLoginAt,
    DateTime CreatedAt);
