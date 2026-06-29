using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Catalog;
using Severino.Api.Contracts.Orders;

namespace Severino.Tests.Integration;

public class OrdersControllerTests : IntegrationTestBase
{
    public OrdersControllerTests() : base(new CustomWebApplicationFactory()) { }

    [Fact]
    public async Task GetOrders_Client_ShouldReturnOnlyOwnOrders()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Diarista");
        var svc = await CreateServiceAsync(cat.id, "Diaria");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");

        SetAuthHeader(clientToken);
        var response = await Client.GetAsync("api/orders");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PagedResult<OrderResponse>>();
        Assert.NotNull(body);
        Assert.Single(body.Items);
    }

    [Fact]
    public async Task GetOrders_Provider_ShouldReturnOnlyOwnOrders()
    {
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, providerToken) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Pintura");
        var svc = await CreateServiceAsync(cat.id, "Pintura Interna");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");

        SetAuthHeader(providerToken);
        var response = await Client.GetAsync("api/orders");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PagedResult<OrderResponse>>();
        Assert.NotNull(body);
        Assert.Single(body.Items);
    }

    [Fact]
    public async Task GetOrderById_ClientOwnOrder_ShouldReturnDetail()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Encanamento");
        var svc = await CreateServiceAsync(cat.id, "Reparo");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");

        SetAuthHeader(clientToken);
        var response = await Client.GetAsync($"api/orders/{order.id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<OrderDetailResponse>();
        Assert.NotNull(body);
        Assert.Equal(order.id, body.Id);
    }

    [Fact]
    public async Task GetOrderById_OtherClient_ShouldReturn403()
    {
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (otherClient, otherToken) = await CreateUserAsync("Client");
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Eletrica");
        var svc = await CreateServiceAsync(cat.id, "Troca");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");

        SetAuthHeader(otherToken);
        var response = await Client.GetAsync($"api/orders/{order.id}");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateOrder_Client_ShouldCreateOrderAndAppointment()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Limpeza");
        var svc = await CreateServiceAsync(cat.id, "Limpeza Profunda");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id, 300m);

        SetAuthHeader(clientToken);
        var request = new CreateOrderRequest(ProviderServiceId: ps.id, ScheduledDate: DateTime.UtcNow.AddDays(2), Notes: "Por favor trazer produtos");
        var response = await Client.PostAsJsonAsync("api/orders", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(body);
        Assert.Equal("pending", body.Status);

        var appointment = await Db.appointments.FirstOrDefaultAsync(a => a.order_id == body.Id);
        Assert.NotNull(appointment);
    }

    [Fact]
    public async Task AcceptOrder_Provider_ShouldUpdateStatus()
    {
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, providerToken) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Diarista");
        var svc = await CreateServiceAsync(cat.id, "Diaria");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");

        SetAuthHeader(providerToken);
        var response = await Client.PutAsync($"api/orders/{order.id}/accept", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(body);
        Assert.Equal("accepted", body.Status);
    }

    [Fact]
    public async Task RejectOrder_Provider_ShouldUpdateStatus()
    {
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, providerToken) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Pintura");
        var svc = await CreateServiceAsync(cat.id, "Pintura");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");

        SetAuthHeader(providerToken);
        var request = new UpdateOrderStatusRequest(Reason: "Indisponivel");
        var response = await Client.PutAsJsonAsync($"api/orders/{order.id}/reject", request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(body);
        Assert.Equal("cancelled", body.Status);
    }

    [Fact]
    public async Task StartOrder_Provider_ShouldUpdateStatusAndAppointment()
    {
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, providerToken) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Marcenaria");
        var svc = await CreateServiceAsync(cat.id, "Montagem");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "accepted");
        await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "SCHEDULED");

        SetAuthHeader(providerToken);
        var response = await Client.PutAsync($"api/orders/{order.id}/start", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(body);
        Assert.Equal("in_progress", body.Status);

        var app = await Db.appointments.FirstAsync(a => a.order_id == order.id);
        Assert.Equal("SCHEDULED", app.status);
    }

    [Fact]
    public async Task CompleteOrder_Provider_ShouldUpdateStatus()
    {
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, providerToken) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Jardinagem");
        var svc = await CreateServiceAsync(cat.id, "Corte");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "in_progress");
        await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "IN_PROGRESS");

        SetAuthHeader(providerToken);
        var response = await Client.PutAsync($"api/orders/{order.id}/complete", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(body);
        Assert.Equal("completed", body.Status);
    }

    [Fact]
    public async Task ConfirmOrder_Client_ShouldUpdateStatus()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Encanamento");
        var svc = await CreateServiceAsync(cat.id, "Reparo");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "completed");
        await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "AWAITING_CONFIRMATION");

        SetAuthHeader(clientToken);
        var response = await Client.PutAsync($"api/orders/{order.id}/confirm", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(body);
        Assert.Equal("confirmed", body.Status);
    }

    [Fact]
    public async Task ConfirmOrder_NotCompleted_ShouldReturn400()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Eletrica");
        var svc = await CreateServiceAsync(cat.id, "Troca");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "pending");

        SetAuthHeader(clientToken);
        var response = await Client.PutAsync($"api/orders/{order.id}/confirm", null);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
