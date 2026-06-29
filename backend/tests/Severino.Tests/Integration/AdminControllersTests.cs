using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Admin;
using Severino.Api.Contracts.Catalog;

namespace Severino.Tests.Integration;

public class AdminControllersTests : IntegrationTestBase
{
    public AdminControllersTests() : base(new CustomWebApplicationFactory()) { }

    private async Task<(Severino.Infrastructure.Entities.Generated.user User, string Token)> CreateAdminAsync()
    {
        var unique = Guid.NewGuid().ToString("N")[..8];
        var email = $"admin_{unique}@test.com";
        var admin = new Severino.Infrastructure.Entities.Generated.user
        {
            full_name = "Admin Teste",
            email = email.ToLowerInvariant(),
            phone = "11999999999",
            password_hash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            role = "Admin",
            status = "Active",
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };
        Db.users.Add(admin);
        await Db.SaveChangesAsync();

        var token = TestAuthHelper.GenerateAccessToken(admin);
        return (admin, token);
    }

    [Fact]
    public async Task AdminUsers_GetAll_ShouldReturnPagedUsers()
    {
        var (_, adminToken) = await CreateAdminAsync();
        var (_, _) = await CreateUserAsync("Client");
        var (_, _) = await CreateUserAsync("Provider");

        SetAuthHeader(adminToken);
        var response = await Client.GetAsync("api/admin/users");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PagedResult<AdminUserResponse>>();
        Assert.NotNull(body);
        Assert.True(body.TotalCount >= 2);
    }

    [Fact]
    public async Task AdminUsers_GetById_ShouldReturnUser()
    {
        var (_, adminToken) = await CreateAdminAsync();
        var (user, _) = await CreateUserAsync("Client");

        SetAuthHeader(adminToken);
        var response = await Client.GetAsync($"api/admin/users/{user.id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<AdminUserResponse>();
        Assert.NotNull(body);
        Assert.Equal(user.id, body.Id);
    }

    [Fact]
    public async Task AdminUsers_ToggleBan_ShouldToggleStatus()
    {
        var (_, adminToken) = await CreateAdminAsync();
        var (user, _) = await CreateUserAsync("Client");

        SetAuthHeader(adminToken);
        var response = await Client.PutAsync($"api/admin/users/{user.id}/ban", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<AdminUserResponse>();
        Assert.NotNull(body);
        Assert.Equal("Inactive", body.Status);
    }

    [Fact]
    public async Task AdminUsers_ToggleBan_RootUser_ShouldReturn400()
    {
        var (_, adminToken) = await CreateAdminAsync();

        SetAuthHeader(adminToken);
        var response = await Client.PutAsync("api/admin/users/1/ban", null);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AdminUsers_GetStats_ShouldReturnCounts()
    {
        var (_, adminToken) = await CreateAdminAsync();
        var (_, _) = await CreateUserAsync("Client");
        var (_, _) = await CreateUserAsync("Provider");

        SetAuthHeader(adminToken);
        var response = await Client.GetAsync("api/admin/users/stats");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("totalUsers", json);
    }

    [Fact]
    public async Task AdminOrders_GetAll_ShouldReturnPagedOrders()
    {
        var (_, adminToken) = await CreateAdminAsync();
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Diarista");
        var svc = await CreateServiceAsync(cat.id, "Diaria");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");

        SetAuthHeader(adminToken);
        var response = await Client.GetAsync("api/admin/orders?page=1&pageSize=10");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PagedResult<AdminOrderResponse>>();
        Assert.NotNull(body);
        Assert.Equal(1, body.Items.Count);
    }

    [Fact]
    public async Task AdminOrders_GetById_ShouldReturnOrder()
    {
        var (_, adminToken) = await CreateAdminAsync();
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Pintura");
        var svc = await CreateServiceAsync(cat.id, "Pintura");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");

        SetAuthHeader(adminToken);
        var response = await Client.GetAsync($"api/admin/orders/{order.id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<AdminOrderResponse>();
        Assert.NotNull(body);
        Assert.Equal(order.id, body.Id);
    }

    [Fact]
    public async Task AdminOrders_UpdateStatus_ShouldUpdateOrder()
    {
        var (_, adminToken) = await CreateAdminAsync();
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Marcenaria");
        var svc = await CreateServiceAsync(cat.id, "Montagem");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");

        SetAuthHeader(adminToken);
        var response = await Client.PutAsJsonAsync($"api/admin/orders/{order.id}/status", "cancelled");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var refreshed = await Db.orders.FindAsync(order.id);
        Assert.Equal("pending", refreshed!.status);
    }

    [Fact]
    public async Task AdminOrders_GetStats_ShouldReturnStats()
    {
        var (_, adminToken) = await CreateAdminAsync();

        SetAuthHeader(adminToken);
        var response = await Client.GetAsync("api/admin/orders/stats");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("total", json);
    }

    [Fact]
    public async Task AdminConfigs_GetAll_ShouldReturnConfigs()
    {
        var (_, adminToken) = await CreateAdminAsync();
        if (!await Db.configs.AnyAsync(c => c.key == "TestConfig"))
        {
            Db.configs.Add(new Severino.Infrastructure.Entities.Generated.config
            {
                key = "TestConfig",
                value = "test-value",
                type = "string",
                is_editable = true,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            });
            await Db.SaveChangesAsync();
        }

        SetAuthHeader(adminToken);
        var response = await Client.GetAsync("api/admin/configs");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("AppOnline", json);
    }

    [Fact]
    public async Task AdminConfigs_GetByKey_ShouldReturnConfig()
    {
        var (_, adminToken) = await CreateAdminAsync();
        if (!await Db.configs.AnyAsync(c => c.key == "TestConfig2"))
        {
            Db.configs.Add(new Severino.Infrastructure.Entities.Generated.config
            {
                key = "TestConfig2",
                value = "value2",
                type = "string",
                is_editable = true,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            });
            await Db.SaveChangesAsync();
        }

        SetAuthHeader(adminToken);
        var response = await Client.GetAsync("api/admin/configs/AppOnline");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task AdminConfigs_Update_ShouldUpdateEditableConfig()
    {
        var (_, adminToken) = await CreateAdminAsync();
        if (!await Db.configs.AnyAsync(c => c.key == "EditableConfig"))
        {
            Db.configs.Add(new Severino.Infrastructure.Entities.Generated.config
            {
                key = "EditableConfig",
                value = "old",
                type = "string",
                is_editable = true,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            });
            await Db.SaveChangesAsync();
        }

        SetAuthHeader(adminToken);
        var request = new UpdateConfigRequest { Value = "new-value" };
        var response = await Client.PutAsJsonAsync("api/admin/configs/EditableConfig", request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var refreshed = await Db.configs.AsNoTracking().FirstAsync(c => c.key == "EditableConfig");
        Assert.Equal("new-value", refreshed.value);
    }

    [Fact]
    public async Task AdminConfigs_Update_NonEditable_ShouldReturn400()
    {
        var (_, adminToken) = await CreateAdminAsync();
        if (!await Db.configs.AnyAsync(c => c.key == "LockedConfig"))
        {
            Db.configs.Add(new Severino.Infrastructure.Entities.Generated.config
            {
                key = "LockedConfig",
                value = "locked",
                type = "string",
                is_editable = false,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            });
            await Db.SaveChangesAsync();
        }

        SetAuthHeader(adminToken);
        var request = new UpdateConfigRequest { Value = "new" };
        var response = await Client.PutAsJsonAsync("api/admin/configs/LockedConfig", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AdminDisputes_GetAll_ShouldReturnDisputes()
    {
        var (_, adminToken) = await CreateAdminAsync();
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Diarista");
        var svc = await CreateServiceAsync(cat.id, "Diaria");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");
        var app = await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "SCHEDULED");
        await CreateDisputeAsync(app.id, clientUser.id);

        SetAuthHeader(adminToken);
        var response = await Client.GetAsync("api/admin/disputes");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PagedResult<DisputeResponse>>();
        Assert.NotNull(body);
        Assert.Single(body.Items);
    }

    [Fact]
    public async Task AdminDisputes_Resolve_ShouldUpdateDisputeAndOrder()
    {
        var (_, adminToken) = await CreateAdminAsync();
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Pintura");
        var svc = await CreateServiceAsync(cat.id, "Pintura");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");
        var app = await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "SCHEDULED");
        var dispute = await CreateDisputeAsync(app.id, clientUser.id);

        SetAuthHeader(adminToken);
        var request = new ResolveDisputeRequest(Winner: "client");
        var response = await Client.PostAsJsonAsync($"api/admin/disputes/{dispute.id}/resolve", request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<DisputeResponse>();
        Assert.NotNull(body);
        Assert.Equal("RESOLVED", body.Status);

        var refreshedOrder = await Db.orders.FindAsync(order.id);
        Assert.Equal("pending", refreshedOrder!.status);
    }

    [Fact]
    public async Task AdminDisputes_Resolve_InvalidWinner_ShouldReturn400()
    {
        var (_, adminToken) = await CreateAdminAsync();
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Marcenaria");
        var svc = await CreateServiceAsync(cat.id, "Montagem");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");
        var app = await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "SCHEDULED");
        var dispute = await CreateDisputeAsync(app.id, clientUser.id);

        SetAuthHeader(adminToken);
        var request = new ResolveDisputeRequest(Winner: "invalid");
        var response = await Client.PostAsJsonAsync($"api/admin/disputes/{dispute.id}/resolve", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
