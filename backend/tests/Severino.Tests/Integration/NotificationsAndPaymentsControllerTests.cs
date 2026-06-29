using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Notifications;
using Severino.Api.Contracts.Payments;

namespace Severino.Tests.Integration;

public class NotificationsControllerTests : IntegrationTestBase
{
    public NotificationsControllerTests() : base(new CustomWebApplicationFactory()) { }

    [Fact]
    public async Task GetNotifications_ShouldReturnUserNotifications()
    {
        var (user, token) = await CreateUserAsync("Client");
        await CreateNotificationAsync(user.id, "Notificacao 1");
        await CreateNotificationAsync(user.id, "Notificacao 2");

        SetAuthHeader(token);
        var response = await Client.GetAsync("api/notifications");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<List<NotificationResponse>>();
        Assert.NotNull(body);
        Assert.Equal(2, body.Count);
    }

    [Fact]
    public async Task GetUnreadCount_ShouldReturnCorrectCount()
    {
        var (user, token) = await CreateUserAsync("Client");
        await CreateNotificationAsync(user.id);
        await CreateNotificationAsync(user.id);
        var read = await CreateNotificationAsync(user.id);
        read.read_at = DateTime.UtcNow;
        read.status = "READ";
        await Db.SaveChangesAsync();

        SetAuthHeader(token);
        var response = await Client.GetAsync("api/notifications/unread-count");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<UnreadCountResponse>();
        Assert.NotNull(body);
        Assert.Equal(2, body.Count);
    }

    [Fact]
    public async Task MarkAsRead_ShouldUpdateNotification()
    {
        var (user, token) = await CreateUserAsync("Client");
        var n = await CreateNotificationAsync(user.id);

        SetAuthHeader(token);
        var response = await Client.PutAsync($"api/notifications/{n.id}/read", null);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var refreshed = await Db.notifications.AsNoTracking().FirstAsync(x => x.id == n.id);
        Assert.Equal("READ", refreshed!.status);
        Assert.NotNull(refreshed.read_at);
    }

    [Fact]
    public async Task MarkAsRead_OtherUserNotification_ShouldReturn404()
    {
        var (user, token) = await CreateUserAsync("Client");
        var (other, _) = await CreateUserAsync("Client");
        var n = await CreateNotificationAsync(other.id);

        SetAuthHeader(token);
        var response = await Client.PutAsync($"api/notifications/{n.id}/read", null);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MarkAllAsRead_ShouldUpdateAllNotifications()
    {
        var (user, token) = await CreateUserAsync("Client");
        await CreateNotificationAsync(user.id);
        await CreateNotificationAsync(user.id);

        SetAuthHeader(token);
        var response = await Client.PutAsync("api/notifications/read-all", null);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var unreadCount = await Db.notifications.CountAsync(n => n.user_id == user.id && n.read_at == null);
        Assert.Equal(0, unreadCount);
    }
}

public class PaymentsControllerTests : IntegrationTestBase
{
    public PaymentsControllerTests() : base(new CustomWebApplicationFactory()) { }

    [Fact]
    public async Task GetPayments_Client_ShouldReturnOwnPayments()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Diarista");
        var svc = await CreateServiceAsync(cat.id, "Diaria");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "confirmed");
        await CreatePaymentAsync(order.id, client.id, provider.id);

        SetAuthHeader(clientToken);
        var response = await Client.GetAsync("api/payments");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<List<PaymentResponse>>();
        Assert.NotNull(body);
        Assert.Single(body);
    }

    [Fact]
    public async Task GetPaymentById_ClientOwn_ShouldReturnPayment()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Pintura");
        var svc = await CreateServiceAsync(cat.id, "Pintura");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "confirmed");
        var payment = await CreatePaymentAsync(order.id, client.id, provider.id);

        SetAuthHeader(clientToken);
        var response = await Client.GetAsync($"api/payments/{payment.id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PaymentResponse>();
        Assert.NotNull(body);
        Assert.Equal(payment.id, body.Id);
    }

    [Fact]
    public async Task GetPaymentById_OtherClient_ShouldReturn403()
    {
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (otherClient, otherToken) = await CreateUserAsync("Client");
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Marcenaria");
        var svc = await CreateServiceAsync(cat.id, "Montagem");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "confirmed");
        var payment = await CreatePaymentAsync(order.id, client.id, provider.id);

        SetAuthHeader(otherToken);
        var response = await Client.GetAsync($"api/payments/{payment.id}");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreatePayment_Client_ShouldCreatePayment()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Jardinagem");
        var svc = await CreateServiceAsync(cat.id, "Corte");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "confirmed");

        SetAuthHeader(clientToken);
        var request = new CreatePaymentRequest(OrderId: order.id, Method: "credit_card", CardToken: null);
        var response = await Client.PostAsJsonAsync("api/payments", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<PaymentResponse>();
        Assert.NotNull(body);
        Assert.Equal(order.id, body.OrderId);
        Assert.Equal("PENDING", body.Status);
    }

    [Fact]
    public async Task GetPaymentStatus_ShouldReturnSimulatedStatus()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Eletrica");
        var svc = await CreateServiceAsync(cat.id, "Troca");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "confirmed");
        var payment = await CreatePaymentAsync(order.id, client.id, provider.id);

        SetAuthHeader(clientToken);
        var response = await Client.GetAsync($"api/payments/{payment.id}/status");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PaymentStatusResponse>();
        Assert.NotNull(body);
        Assert.NotNull(body.Status);
    }
}
