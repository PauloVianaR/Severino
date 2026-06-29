using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Severino.Api.Contracts.Auth;
using Severino.Infrastructure.Entities.Generated;

namespace Severino.Tests.Integration;

public class AuthControllerTests : IntegrationTestBase
{
    public AuthControllerTests() : base(new CustomWebApplicationFactory()) { }

    [Fact]
    public async Task RegisterClient_ShouldReturn201AndAuthResponse()
    {
        var uniqueEmail = $"cliente-{Guid.NewGuid():N}@test.com";
        var request = new RegisterClientRequest(
            FullName: "Cliente Teste",
            Email: uniqueEmail,
            Password: "Test@123",
            Phone: "11999999999",
            TaxId: "12345678901",
            Address: null);

        var response = await Client.PostAsJsonAsync("api/auth/register/client", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(body);
        Assert.NotNull(body.AccessToken);
        Assert.NotNull(body.RefreshToken);
        Assert.Equal("Client", body.Role);
    }

    [Fact]
    public async Task RegisterProvider_ShouldReturn201AndAuthResponse()
    {
        var request = new RegisterProviderRequest(
            FullName: "Prestador Teste",
            Email: "prestador@test.com",
            Password: "Test@123",
            Phone: "11999999999",
            PrimaryDocument: "12345678000195",
            Description: "Prestador de teste",
            ServiceRadiusKm: 10m,
            Address: null);

        var response = await Client.PostAsJsonAsync("api/auth/register/provider", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(body);
        Assert.Equal("Provider", body.Role);
    }

    [Fact]
    public async Task RegisterClient_DuplicateEmail_ShouldReturn400()
    {
        var request = new RegisterClientRequest(
            FullName: "Cliente Teste",
            Email: "dup@test.com",
            Password: "Test@123",
            Phone: "11999999999",
            TaxId: "12345678901",
            Address: null);

        var r1 = await Client.PostAsJsonAsync("api/auth/register/client", request);
        Assert.Equal(HttpStatusCode.Created, r1.StatusCode);

        var r2 = await Client.PostAsJsonAsync("api/auth/register/client", request);
        Assert.Equal(HttpStatusCode.BadRequest, r2.StatusCode);
    }

    [Fact]
    public async Task Login_ValidCredentials_ShouldReturn200AndTokens()
    {
        var email = "login@test.com";
        var password = "Test@123";
        var (_, _) = await CreateUserAsync("Client", email, password);

        var request = new LoginRequest(Email: email, Password: password);
        var response = await Client.PostAsJsonAsync("api/auth/login", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(body);
        Assert.NotNull(body.AccessToken);
    }

    [Fact]
    public async Task Login_InvalidPassword_ShouldReturn401()
    {
        var email = "badlogin@test.com";
        var (_, _) = await CreateUserAsync("Client", email, "Test@123");

        var request = new LoginRequest(Email: email, Password: "WrongPass");
        var response = await Client.PostAsJsonAsync("api/auth/login", request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_Authenticated_ShouldReturnUserDetails()
    {
        var (user, token) = await CreateUserAsync("Client");
        SetAuthHeader(token);

        var response = await Client.GetAsync("api/auth/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains(user.email, json);
    }

    [Fact]
    public async Task Me_Unauthenticated_ShouldReturn401()
    {
        Client.DefaultRequestHeaders.Authorization = null;
        var response = await Client.GetAsync("api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_ShouldReturn204()
    {
        var (_, token) = await CreateUserAsync("Client");
        SetAuthHeader(token);

        var response = await Client.PostAsJsonAsync("api/auth/logout", new RefreshRequest(RefreshToken: "dummy"));
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_InvalidToken_ShouldReturn401()
    {
        var request = new RefreshRequest(RefreshToken: "invalid-token");
        var response = await Client.PostAsJsonAsync("api/auth/refresh", request);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
