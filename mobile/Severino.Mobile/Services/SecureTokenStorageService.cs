namespace Severino.Mobile.Services;

public sealed class SecureTokenStorageService : ITokenStorageService
{
    private const string AccessTokenKey = "access_token";
    private const string RefreshTokenKey = "refresh_token";
    private const string RoleKey = "user_role";
    private const string UserIdKey = "user_id";

    public Task<string?> GetAccessTokenAsync() => SecureStorage.Default.GetAsync(AccessTokenKey);
    public Task<string?> GetRefreshTokenAsync() => SecureStorage.Default.GetAsync(RefreshTokenKey);
    public Task<string?> GetRoleAsync() => SecureStorage.Default.GetAsync(RoleKey);
    public Task<string?> GetUserIdAsync() => SecureStorage.Default.GetAsync(UserIdKey);

    public async Task SaveTokensAsync(string accessToken, string refreshToken, string role, string usuarioId)
    {
        await SecureStorage.Default.SetAsync(AccessTokenKey, accessToken);
        await SecureStorage.Default.SetAsync(RefreshTokenKey, refreshToken);
        await SecureStorage.Default.SetAsync(RoleKey, role);
        await SecureStorage.Default.SetAsync(UserIdKey, usuarioId);
    }

    public Task ClearAsync()
    {
        SecureStorage.Default.Remove(AccessTokenKey);
        SecureStorage.Default.Remove(RefreshTokenKey);
        SecureStorage.Default.Remove(RoleKey);
        SecureStorage.Default.Remove(UserIdKey);
        return Task.CompletedTask;
    }
}
