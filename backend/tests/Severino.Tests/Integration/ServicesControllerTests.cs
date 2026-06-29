using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Catalog;
using Severino.Infrastructure.Entities.Generated;

namespace Severino.Tests.Integration;

public class ServicesControllerTests : IntegrationTestBase
{
    public ServicesControllerTests() : base(new CustomWebApplicationFactory()) { }

    [Fact]
    public async Task GetCategories_ShouldReturnActiveCategories()
    {
        await CreateCategoryAsync("Eletrica");
        await CreateCategoryAsync("Hidraulica");

        var response = await Client.GetAsync("api/services/categories");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<List<CategoryDto>>();
        Assert.NotNull(body);
        Assert.True(body.Count >= 2);
    }

    [Fact]
    public async Task GetCategoryById_ShouldReturnCategoryWithServices()
    {
        var cat = await CreateCategoryAsync("Marcenaria");
        await CreateServiceAsync(cat.id, "Montagem de Moveis");

        var response = await Client.GetAsync($"api/services/categories/{cat.id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("Montagem de Moveis", json);
    }

    [Fact]
    public async Task GetCategoryById_NotFound_ShouldReturn404()
    {
        var response = await Client.GetAsync("api/services/categories/999999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetServices_ShouldReturnPagedResult()
    {
        var cat = await CreateCategoryAsync("Pintura");
        await CreateServiceAsync(cat.id, "Pintura Interna");

        var response = await Client.GetAsync("api/services?page=1&pageSize=10");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PagedResult<ServiceDto>>();
        Assert.NotNull(body);
        Assert.True(body.TotalCount >= 1);
    }

    [Fact]
    public async Task GetServices_WithSearch_ShouldFilterResults()
    {
        var cat = await CreateCategoryAsync("Jardinagem");
        await CreateServiceAsync(cat.id, "Corte de Grama");

        var response = await Client.GetAsync("api/services?search=grama");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PagedResult<ServiceDto>>();
        Assert.NotNull(body);
        Assert.True(body.Items.Any(i => i.Name.Contains("Grama", StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public async Task GetServiceById_ShouldReturnService()
    {
        var cat = await CreateCategoryAsync("Limpeza");
        var svc = await CreateServiceAsync(cat.id, "Limpeza Residencial");

        var response = await Client.GetAsync($"api/services/{svc.id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ServiceDto>();
        Assert.NotNull(body);
        Assert.Equal(svc.id, body.Id);
    }

    [Fact]
    public async Task GetMyServices_Provider_ShouldReturnProviderServices()
    {
        var (user, token) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == user.id);
        var cat = await CreateCategoryAsync("Diarista");
        var svc = await CreateServiceAsync(cat.id, "Diaria");
        await CreateProviderServiceAsync(provider.id, svc.id, 150m);

        SetAuthHeader(token);
        var response = await Client.GetAsync("api/services/my");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<List<ProviderServiceDto>>();
        Assert.NotNull(body);
        Assert.Single(body);
    }

    [Fact]
    public async Task GetMyServices_Client_ShouldReturn403()
    {
        var (_, token) = await CreateUserAsync("Client");
        SetAuthHeader(token);
        var response = await Client.GetAsync("api/services/my");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AddMyService_ShouldCreateProviderService()
    {
        var (user, token) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == user.id);
        var cat = await CreateCategoryAsync("Encanamento");
        var svc = await CreateServiceAsync(cat.id, "Reparo de Vazamento");

        SetAuthHeader(token);
        var request = new VincularServiceRequest(ServiceId: svc.id, CustomPrice: 120m, CustomRadiusKm: 15m);
        var response = await Client.PostAsJsonAsync("api/services/my", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ProviderServiceDto>();
        Assert.NotNull(body);
        Assert.Equal(svc.id, body.ServiceId);
    }

    [Fact]
    public async Task AddMyService_Duplicate_ShouldReturn400()
    {
        var (user, token) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == user.id);
        var cat = await CreateCategoryAsync("Eletrica");
        var svc = await CreateServiceAsync(cat.id, "Troca de Tomada");
        await CreateProviderServiceAsync(provider.id, svc.id);

        SetAuthHeader(token);
        var request = new VincularServiceRequest(ServiceId: svc.id, CustomPrice: null, CustomRadiusKm: null);
        var response = await Client.PostAsJsonAsync("api/services/my", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateMyService_ShouldModifyProviderService()
    {
        var (user, token) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == user.id);
        var cat = await CreateCategoryAsync("Pintura");
        var svc = await CreateServiceAsync(cat.id, "Pintura Externa");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id, 200m);

        SetAuthHeader(token);
        var request = new UpdateProviderServiceRequest(CustomPrice: 250m, CustomRadiusKm: 20m, IsActive: true);
        var response = await Client.PutAsJsonAsync($"api/services/my/{ps.id}", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ProviderServiceDto>();
        Assert.NotNull(body);
        Assert.Equal(250m, body.CustomPrice);
    }

    [Fact]
    public async Task DeleteMyService_ShouldSoftDelete()
    {
        var (user, token) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == user.id);
        var cat = await CreateCategoryAsync("Marcenaria");
        var svc = await CreateServiceAsync(cat.id, "Montagem");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);

        SetAuthHeader(token);
        var response = await Client.DeleteAsync($"api/services/my/{ps.id}");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var refreshed = await Db.provider_services.FindAsync(ps.id);
        Assert.NotNull(refreshed);
        Assert.True(refreshed.is_active);
    }
}
