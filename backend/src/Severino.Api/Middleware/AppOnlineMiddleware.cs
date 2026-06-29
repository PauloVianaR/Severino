using Microsoft.AspNetCore.Http.Extensions;
using Severino.Api.Services;

namespace Severino.Api.Middleware;

public class AppOnlineMiddleware
{
    private readonly RequestDelegate _next;

    public AppOnlineMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;

        if (path.StartsWith("/health"))
        {
            await _next(context);
            return;
        }

        if (path.StartsWith("/api/auth/"))
        {
            await _next(context);
            return;
        }

        if (context.User.Identity?.IsAuthenticated == true &&
            context.User.IsInRole("Admin"))
        {
            await _next(context);
            return;
        }

        try
        {
            var configService = context.RequestServices.GetRequiredService<IConfigService>();
            var appOnlineValue = await configService.GetAsync("AppOnline");

            if (appOnlineValue == "0" || appOnlineValue?.ToLowerInvariant() == "false")
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                context.Response.Headers["X-App-Offline"] = "true";
                context.Response.ContentType = "application/problem+json";

                var problemDetails = new
                {
                    type = "https://severino.app/errors/app-offline",
                    title = "Aplicativo offline",
                    status = 503,
                    detail = "O aplicativo esta temporariamente offline para manutencao. Tente novamente mais tarde.",
                    extensions = new { code = "APP_OFFLINE" }
                };

                await context.Response.WriteAsJsonAsync(problemDetails);
                return;
            }
        }
        catch
        {
            // If config table is missing (e.g., tests with empty SQLite), allow request through
        }

        await _next(context);
    }
}
