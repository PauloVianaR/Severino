using System.Net;
using System.Net.Http.Json;
using Severino.Api.Contracts.Profile;

namespace Severino.Tests.Integration;

public class ProfileControllerTests : IntegrationTestBase
{
    public ProfileControllerTests() : base(new CustomWebApplicationFactory()) { }

    [Fact]
    public async Task GetProfile_Client_ShouldReturnProfile()
    {
        var (user, token) = await CreateUserAsync("Client");
        SetAuthHeader(token);

        var response = await Client.GetAsync("api/profile");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ProfileResponse>();
        Assert.NotNull(body);
        Assert.Equal(user.id, body.UserId);
        Assert.Equal("Client", body.Role);
    }

    [Fact]
    public async Task GetProfile_Provider_ShouldReturnProfile()
    {
        var (user, token) = await CreateUserAsync("Provider");
        SetAuthHeader(token);

        var response = await Client.GetAsync("api/profile");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ProfileResponse>();
        Assert.NotNull(body);
        Assert.Equal("Provider", body.Role);
        Assert.NotNull(body.Description);
    }

    [Fact]
    public async Task UpdateProfile_Client_ShouldUpdateFields()
    {
        var (user, token) = await CreateUserAsync("Client");
        SetAuthHeader(token);

        var request = new UpdateProfileRequest(
            FullName: "Novo Nome",
            Phone: "11988887777",
            TaxId: "98765432109",
            BirthDate: new DateOnly(1990, 1, 1),
            PrimaryDocument: null,
            Description: null,
            Latitude: -22.0m,
            Longitude: -47.0m,
            RadiusKm: 20m,
            DefaultServiceRadiusKm: null);

        var response = await Client.PutAsJsonAsync("api/profile", request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ProfileResponse>();
        Assert.NotNull(body);
        Assert.Equal("Novo Nome", body.FullName);
        Assert.Equal(-22.0m, body.Latitude);
    }

    [Fact]
    public async Task UpdateProfile_Provider_ShouldUpdateFields()
    {
        var (user, token) = await CreateUserAsync("Provider");
        SetAuthHeader(token);

        var request = new UpdateProfileRequest(
            FullName: "Prestador Atualizado",
            Phone: "11977776666",
            TaxId: null,
            BirthDate: null,
            Latitude: -21.0m,
            Longitude: -48.0m,
            RadiusKm: 25m,
            PrimaryDocument: "98765432000199",
            Description: "Nova descricao",
            DefaultServiceRadiusKm: 15m);

        var response = await Client.PutAsJsonAsync("api/profile", request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ProfileResponse>();
        Assert.NotNull(body);
        Assert.Equal("Nova descricao", body.Description);
        Assert.Equal(15m, body.DefaultServiceRadiusKm);
    }

    [Fact]
    public async Task ChangePassword_CorrectCurrent_ShouldReturn204()
    {
        var password = "OldPass@123";
        var (user, token) = await CreateUserAsync("Client", password: password);
        SetAuthHeader(token);

        var request = new ChangePasswordRequest(CurrentPassword: password, NewPassword: "NewPass@456");
        var response = await Client.PutAsJsonAsync("api/profile/password", request);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_WrongCurrent_ShouldReturn400()
    {
        var (user, token) = await CreateUserAsync("Client", password: "Correct@123");
        SetAuthHeader(token);

        var request = new ChangePasswordRequest(CurrentPassword: "Wrong@123", NewPassword: "NewPass@456");
        var response = await Client.PutAsJsonAsync("api/profile/password", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UploadAvatar_ShouldReturn200()
    {
        var (_, token) = await CreateUserAsync("Client");
        SetAuthHeader(token);

        var response = await Client.PostAsync("api/profile/avatar", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<AvatarUploadResponse>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrEmpty(body.AvatarPath));
    }
}
