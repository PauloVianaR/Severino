namespace Severino.Api.Contracts.Auth;

public sealed record AuthResponse(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn,
    string Role,
    ulong UserId,
    string FullName);
