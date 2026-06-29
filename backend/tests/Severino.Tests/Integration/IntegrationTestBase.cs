using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Severino.Api.Contracts.Auth;
using Severino.Infrastructure.Data;
using Severino.Infrastructure.Entities.Generated;

namespace Severino.Tests.Integration;

[Collection("Integration Tests")]
public abstract class IntegrationTestBase : IDisposable
{
    protected readonly CustomWebApplicationFactory Factory;
    protected readonly HttpClient Client;
    protected readonly SeverinoDbContext Db;
    private readonly IServiceScope _scope;

    protected IntegrationTestBase(CustomWebApplicationFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
        _scope = factory.Services.CreateScope();
        Db = _scope.ServiceProvider.GetRequiredService<SeverinoDbContext>();
        Db.Database.EnsureDeleted();
        Db.Database.EnsureCreated();

        // Seed default config required by AppOnlineMiddleware
        if (!Db.configs.Any(c => c.key == "AppOnline"))
        {
            Db.configs.Add(new config
            {
                key = "AppOnline",
                value = "1",
                type = "string",
                is_editable = true,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            });
            Db.SaveChanges();
        }
    }

    public void Dispose()
    {
        _scope.Dispose();
        Client.Dispose();
    }

    protected void SetAuthHeader(string token)
    {
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    protected async Task<(user User, string Token)> CreateUserAsync(string role, string? email = null, string password = "Test@123")
    {
        var unique = Guid.NewGuid().ToString("N")[..8];
        var actualEmail = email ?? $"{role.ToLowerInvariant()}_{unique}@test.com";
        var user = new user
        {
            full_name = $"Test {role}",
            email = actualEmail.ToLowerInvariant(),
            phone = "11999999999",
            password_hash = BCrypt.Net.BCrypt.HashPassword(password),
            role = role,
            status = "Active",
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };
        Db.users.Add(user);
        await Db.SaveChangesAsync();

        if (role == "Client")
        {
            var client = new client
            {
                user_id = user.id,
                tax_id = $"{Guid.NewGuid():N}"[..14],
                latitude = -23.5505m,
                longitude = -46.6333m,
                radius_km = 10m,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            };
            Db.clients.Add(client);
            await Db.SaveChangesAsync();

            var address = new address
            {
                user_id = user.id,
                client_id = client.id,
                address_type = "Primary",
                street = "Rua Teste",
                number = "123",
                city = "Sao Paulo",
                state = "SP",
                zip_code = "01001000",
                is_primary = true,
                latitude = -23.5505m,
                longitude = -46.6333m,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            };
            Db.addresses.Add(address);
            await Db.SaveChangesAsync();
        }
        else if (role == "Provider")
        {
            var provider = new provider
            {
                user_id = user.id,
                primary_document = $"{Guid.NewGuid():N}"[..14],
                description = "Prestador de teste",
                latitude = -23.5505m,
                longitude = -46.6333m,
                radius_km = 10m,
                default_service_radius_km = 10m,
                is_active = true,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            };
            Db.providers.Add(provider);
            await Db.SaveChangesAsync();
        }

        var token = TestAuthHelper.GenerateAccessToken(user);
        return (user, token);
    }

    protected async Task<category> CreateCategoryAsync(string name = "Categoria Teste")
    {
        var unique = Guid.NewGuid().ToString("N")[..6];
        var cat = new category
        {
            name = $"{name} {unique}",
            slug = $"categoria-{unique}",
            description = "Descricao teste",
            icon = "icon-test",
            is_active = true,
            sort_order = 0,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };
        Db.categories.Add(cat);
        await Db.SaveChangesAsync();
        return cat;
    }

    protected async Task<service> CreateServiceAsync(ulong categoryId, string name = "Servico Teste")
    {
        var unique = Guid.NewGuid().ToString("N")[..6];
        var svc = new service
        {
            category_id = categoryId,
            name = $"{name} {unique}",
            description = "Descricao servico teste",
            base_price = 100m,
            is_active = true,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };
        Db.services.Add(svc);
        await Db.SaveChangesAsync();
        return svc;
    }

    protected async Task<provider_service> CreateProviderServiceAsync(ulong providerId, ulong serviceId, decimal? customPrice = null)
    {
        var ps = new provider_service
        {
            provider_id = providerId,
            service_id = serviceId,
            custom_price = customPrice,
            custom_radius_km = 10m,
            is_active = true,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };
        Db.provider_services.Add(ps);
        await Db.SaveChangesAsync();
        return ps;
    }

    protected async Task<order> CreateOrderAsync(ulong clientId, ulong providerId, ulong providerServiceId, ulong addressId, string status = "pending")
    {
        var order = new order
        {
            client_id = clientId,
            provider_id = providerId,
            provider_service_id = providerServiceId,
            service_address_id = addressId,
            title = "Pedido Teste",
            description = "Descricao pedido teste",
            base_amount = 100m,
            final_amount = 100m,
            desired_at = DateTime.UtcNow.AddDays(1),
            status = status,
            category_id = (await Db.categories.FirstOrDefaultAsync())?.id ?? 0,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };
        Db.orders.Add(order);
        await Db.SaveChangesAsync();
        return order;
    }

    protected async Task<appointment> CreateAppointmentAsync(ulong orderId, ulong clientId, ulong providerId, ulong addressId, string status = "SCHEDULED")
    {
        var app = new appointment
        {
            order_id = orderId,
            client_id = clientId,
            provider_id = providerId,
            address_id = addressId,
            start_at = DateTime.UtcNow.AddDays(1),
            final_amount = 100m,
            status = status,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };
        Db.appointments.Add(app);
        await Db.SaveChangesAsync();
        return app;
    }

    protected async Task<notification> CreateNotificationAsync(ulong userId, string title = "Notificacao Teste")
    {
        var n = new notification
        {
            user_id = userId,
            type = "test",
            title = title,
            message = "Mensagem de teste",
            status = "PENDING",
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };
        Db.notifications.Add(n);
        await Db.SaveChangesAsync();
        return n;
    }

    protected async Task<payment> CreatePaymentAsync(ulong orderId, ulong clientId, ulong providerId)
    {
        var p = new payment
        {
            order_id = orderId,
            client_id = clientId,
            provider_id = providerId,
            gateway = "PagBank",
            gateway_order_id = $"order_{Guid.NewGuid():N}",
            idempotency_key = Guid.NewGuid().ToString("N"),
            gross_amount = 100m,
            currency = "BRL",
            status = "PENDING",
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };
        Db.payments.Add(p);
        await Db.SaveChangesAsync();
        return p;
    }

    protected async Task<dispute> CreateDisputeAsync(ulong appointmentId, ulong openedByUserId)
    {
        var d = new dispute
        {
            appointment_id = appointmentId,
            opened_by_user_id = openedByUserId,
            reason = "Servico nao realizado",
            description = "Descricao da disputa",
            status = "OPEN",
            created_at = DateTime.UtcNow
        };
        Db.disputes.Add(d);
        await Db.SaveChangesAsync();
        return d;
    }

    protected async Task<review> CreateReviewAsync(ulong appointmentId, ulong orderId, ulong clientId, ulong providerId, int rating = 5)
    {
        var r = new review
        {
            appointment_id = appointmentId,
            order_id = orderId,
            client_id = clientId,
            provider_id = providerId,
            rating = (byte)rating,
            comment = "Otimo servico",
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };
        Db.reviews.Add(r);
        await Db.SaveChangesAsync();
        return r;
    }

    protected static JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
}
