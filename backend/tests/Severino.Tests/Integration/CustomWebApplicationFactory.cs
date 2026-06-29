using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Serilog;
using Severino.Api;
using Severino.Infrastructure.Data;

namespace Severino.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:;Cache=Shared");
    private bool _initialized;

    public CustomWebApplicationFactory()
    {
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Test");

        // Reset the global Serilog logger to a fresh reloadable instance before each factory.
        // This prevents "The logger is already frozen" when multiple factories are created.
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateBootstrapLogger();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            // Ensure test JWT settings are always present, regardless of file location
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "Severino",
                ["Jwt:Audience"] = "Severino.Clients",
                ["Jwt:Key"] = "TEST_KEY_32_CHARS_MINIMUM_LENGTH!!",
                ["Jwt:SecretKey"] = "TEST_KEY_32_CHARS_MINIMUM_LENGTH!!",
                ["Jwt:ExpirationMinutes"] = "15",
                ["ConnectionStrings:Severino"] = "DataSource=:memory:"
            });
        });

        builder.ConfigureServices(services =>
        {
            if (_initialized)
            {
                return;
            }

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "Test";
                options.DefaultChallengeScheme = "Test";
            }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", _ => { });

            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<SeverinoDbContext>));
            if (descriptor is not null)
                services.Remove(descriptor);

            var connectionDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(SqliteConnection));
            if (connectionDescriptor is not null)
                services.Remove(connectionDescriptor);

            _connection.Open();
            services.AddSingleton(_connection);
            services.AddDbContext<SeverinoDbContext>(options =>
            {
                options.UseSqlite(_connection);
            });

            using var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<SeverinoDbContext>();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            _initialized = true;
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _connection.Dispose();
        }
        base.Dispose(disposing);
    }
}
