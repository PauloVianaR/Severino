using Severino.Api.Contracts.Auth;

namespace Severino.Api.Services.Auth;

public interface IAuthService
{
    Task<AuthResponse> RegisterClientAsync(RegisterClientRequest request, string? ip, string? userAgent);
    Task<AuthResponse> RegisterProviderAsync(RegisterProviderRequest request, string? ip, string? userAgent);
    Task<AuthResponse> LoginAsync(LoginRequest request, string? ip, string? userAgent);
    Task<AuthResponse> RefreshAsync(string refreshToken, string? ip, string? userAgent);
    Task LogoutAsync(string refreshToken);
    Task RevokeAllTokensAsync(ulong userId);
}
