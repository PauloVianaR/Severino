namespace Severino.Mobile.Services;

public interface ITokenStorageService
{
    Task<string?> GetAccessTokenAsync();
    Task<string?> GetRefreshTokenAsync();
    Task<string?> GetRoleAsync();
    Task<string?> GetUserIdAsync();
    Task SaveTokensAsync(string accessToken, string refreshToken, string role, string usuarioId);
    Task ClearAsync();
}
