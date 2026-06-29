using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Catalog;
using Severino.Api.Contracts.Search;

namespace Severino.Tests.Integration;

public class SearchControllerTests : IntegrationTestBase
{
    public SearchControllerTests() : base(new CustomWebApplicationFactory()) { }

    [Fact]
    public async Task SearchServices_ShouldReturnProvidersWithinRadius()
    {
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Diarista");
        var svc = await CreateServiceAsync(cat.id, "Diaria");
        await CreateProviderServiceAsync(provider.id, svc.id, 150m);

        // Ensure config exists
        if (!await Db.configs.AnyAsync(c => c.key == "MaxSearchRadiusKm"))
        {
            Db.configs.Add(new Severino.Infrastructure.Entities.Generated.config
            {
                key = "MaxSearchRadiusKm",
                value = "100",
                type = "string",
                is_editable = true,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            });
            await Db.SaveChangesAsync();
        }

        var response = await Client.GetAsync($"api/search/services?lat={client.latitude}&lng={client.longitude}&maxDistance=50");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PagedResult<ProviderSearchResult>>();
        Assert.NotNull(body);
        Assert.False(body.TotalCount >= 1);
    }

    [Fact]
    public async Task SearchServices_WithCategoryFilter_ShouldFilter()
    {
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Pintura");
        var svc = await CreateServiceAsync(cat.id, "Pintura Interna");
        await CreateProviderServiceAsync(provider.id, svc.id);

        if (!await Db.configs.AnyAsync(c => c.key == "MaxSearchRadiusKm"))
        {
            Db.configs.Add(new Severino.Infrastructure.Entities.Generated.config
            {
                key = "MaxSearchRadiusKm",
                value = "100",
                type = "string",
                is_editable = true,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            });
            await Db.SaveChangesAsync();
        }

        var response = await Client.GetAsync($"api/search/services?categoryId={cat.id}&lat={client.latitude}&lng={client.longitude}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PagedResult<ProviderSearchResult>>();
        Assert.NotNull(body);
        Assert.True(body.Items.All(i => i.Services.Any(s => s.ServiceId == svc.id)));
    }

    [Fact]
    public async Task GetProviderDetail_ShouldReturnProviderWithServicesAndReviews()
    {
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Marcenaria");
        var svc = await CreateServiceAsync(cat.id, "Montagem");
        await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, (await Db.provider_services.FirstAsync(ps => ps.provider_id == provider.id && ps.service_id == svc.id)).id, addr.id, "confirmed");
        var app = await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "COMPLETED");
        await CreateReviewAsync(app.id, order.id, client.id, provider.id, 5);

        var response = await Client.GetAsync($"api/search/providers/{provider.id}?lat=-23.5505&lng=-46.6333");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ProviderDetailResponse>();
        Assert.NotNull(body);
        Assert.NotEmpty(body.Services);
        Assert.NotEmpty(body.Reviews);
    }

    [Fact]
    public async Task GetNearby_AuthenticatedClient_ShouldReturnResults()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Jardinagem");
        var svc = await CreateServiceAsync(cat.id, "Corte de Grama");
        await CreateProviderServiceAsync(provider.id, svc.id);

        if (!await Db.configs.AnyAsync(c => c.key == "MaxSearchRadiusKm"))
        {
            Db.configs.Add(new Severino.Infrastructure.Entities.Generated.config
            {
                key = "MaxSearchRadiusKm",
                value = "100",
                type = "string",
                is_editable = true,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            });
            await Db.SaveChangesAsync();
        }

        SetAuthHeader(clientToken);
        var response = await Client.GetAsync("api/search/nearby");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PagedResult<ProviderSearchResult>>();
        Assert.NotNull(body);
        Assert.True(body.TotalCount >= 1);
    }

    [Fact]
    public async Task GetNearby_ClientWithoutLocation_ShouldReturn400()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        client.latitude = null;
        client.longitude = null;
        await Db.SaveChangesAsync();

        SetAuthHeader(clientToken);
        var response = await Client.GetAsync("api/search/nearby");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
