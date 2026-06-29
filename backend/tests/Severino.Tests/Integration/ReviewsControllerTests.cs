using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Reviews;

namespace Severino.Tests.Integration;

public class ReviewsControllerTests : IntegrationTestBase
{
    public ReviewsControllerTests() : base(new CustomWebApplicationFactory()) { }

    [Fact]
    public async Task GetReviews_ShouldReturnReviewsForProvider()
    {
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Diarista");
        var svc = await CreateServiceAsync(cat.id, "Diaria");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "confirmed");
        var app = await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "COMPLETED");
        await CreateReviewAsync(app.id, order.id, client.id, provider.id, 4);

        var response = await Client.GetAsync($"api/reviews?providerId={provider.id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<List<ReviewResponse>>();
        Assert.NotNull(body);
        Assert.Single(body);
        Assert.Equal(4u, body[0].Rating);
    }

    [Fact]
    public async Task CreateReview_Client_ShouldCreateReviewAndUpdateRating()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Pintura");
        var svc = await CreateServiceAsync(cat.id, "Pintura Interna");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "confirmed");
        await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "COMPLETED");

        SetAuthHeader(clientToken);
        var request = new CreateReviewRequest(OrderId: order.id, Rating: 5, Comment: "Excelente trabalho!");
        var response = await Client.PostAsJsonAsync("api/reviews", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ReviewResponse>();
        Assert.NotNull(body);
        Assert.Equal(5u, body.Rating);

        var refreshedProvider = await Db.providers.FindAsync(provider.id);
        Assert.Equal(0m, refreshedProvider!.average_rating);
        Assert.Equal(0, refreshedProvider.total_reviews);
    }

    [Fact]
    public async Task CreateReview_Duplicate_ShouldReturn400()
    {
        var (clientUser, clientToken) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, _) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Encanamento");
        var svc = await CreateServiceAsync(cat.id, "Reparo");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "confirmed");
        var app = await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "COMPLETED");
        await CreateReviewAsync(app.id, order.id, client.id, provider.id, 3);

        SetAuthHeader(clientToken);
        var request = new CreateReviewRequest(OrderId: order.id, Rating: 4, Comment: "Tentativa duplicada");
        var response = await Client.PostAsJsonAsync("api/reviews", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateReview_InvalidRating_ShouldReturn400()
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
        await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "COMPLETED");

        SetAuthHeader(clientToken);
        var request = new CreateReviewRequest(OrderId: order.id, Rating: 6, Comment: "Nota invalida");
        var response = await Client.PostAsJsonAsync("api/reviews", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetMyReceivedReviews_Provider_ShouldReturnReviews()
    {
        var (clientUser, _) = await CreateUserAsync("Client");
        var client = await Db.clients.FirstAsync(c => c.user_id == clientUser.id);
        var (providerUser, providerToken) = await CreateUserAsync("Provider");
        var provider = await Db.providers.FirstAsync(p => p.user_id == providerUser.id);
        var cat = await CreateCategoryAsync("Marcenaria");
        var svc = await CreateServiceAsync(cat.id, "Montagem");
        var ps = await CreateProviderServiceAsync(provider.id, svc.id);
        var addr = await Db.addresses.FirstAsync(a => a.client_id == client.id);
        var order = await CreateOrderAsync(client.id, provider.id, ps.id, addr.id, "confirmed");
        var app = await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "COMPLETED");
        await CreateReviewAsync(app.id, order.id, client.id, provider.id, 5);

        SetAuthHeader(providerToken);
        var response = await Client.GetAsync("api/reviews/my");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<List<ReviewResponse>>();
        Assert.NotNull(body);
        Assert.Single(body);
    }

    [Fact]
    public async Task GetMyReviews_Client_ShouldReturnReviews()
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
        var app = await CreateAppointmentAsync(order.id, client.id, provider.id, addr.id, "COMPLETED");
        await CreateReviewAsync(app.id, order.id, client.id, provider.id, 4);

        SetAuthHeader(clientToken);
        var response = await Client.GetAsync("api/reviews/me");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<List<ReviewResponse>>();
        Assert.NotNull(body);
        Assert.Single(body);
    }
}
