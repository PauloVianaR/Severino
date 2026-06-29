using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace Severino.AdminWeb.Services;

public class SeverinoAuthStateProvider : AuthenticationStateProvider
{
    private readonly ProtectedSessionStorage _sessionStorage;
    private readonly ClaimsPrincipal _anonymous = new(new ClaimsIdentity());

    public SeverinoAuthStateProvider(ProtectedSessionStorage sessionStorage)
    {
        _sessionStorage = sessionStorage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var tokenResult = await _sessionStorage.GetAsync<string>("access_token");
            if (!tokenResult.Success || string.IsNullOrEmpty(tokenResult.Value))
                return new AuthenticationState(_anonymous);

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(tokenResult.Value);

            if (jwt.ValidTo < DateTime.UtcNow)
                return new AuthenticationState(_anonymous);

            var roleClaim = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role");
            if (roleClaim?.Value != "Admin")
                return new AuthenticationState(_anonymous);

            var identity = new ClaimsIdentity(jwt.Claims, "jwt");
            var user = new ClaimsPrincipal(identity);
            return new AuthenticationState(user);
        }
        catch
        {
            return new AuthenticationState(_anonymous);
        }
    }

    public async Task MarkUserAsAuthenticated(string accessToken, string refreshToken)
    {
        await _sessionStorage.SetAsync("access_token", accessToken);
        await _sessionStorage.SetAsync("refresh_token", refreshToken);

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(accessToken);
        var identity = new ClaimsIdentity(jwt.Claims, "jwt");
        var user = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }

    public async Task MarkUserAsLoggedOut()
    {
        await _sessionStorage.DeleteAsync("access_token");
        await _sessionStorage.DeleteAsync("refresh_token");
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
    }

    public async Task<string?> GetAccessTokenAsync()
    {
        var result = await _sessionStorage.GetAsync<string>("access_token");
        return result.Success ? result.Value : null;
    }

    public async Task<string?> GetRefreshTokenAsync()
    {
        var result = await _sessionStorage.GetAsync<string>("refresh_token");
        return result.Success ? result.Value : null;
    }
}
