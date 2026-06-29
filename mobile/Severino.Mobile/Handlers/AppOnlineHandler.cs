using System.Net;
using Severino.Mobile.Services;

namespace Severino.Mobile.Handlers;

public class AppOnlineHandler : DelegatingHandler
{
    private readonly ITokenStorageService _tokenStorage;

    public AppOnlineHandler(ITokenStorageService tokenStorage)
    {
        _tokenStorage = tokenStorage;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.ServiceUnavailable &&
            response.Headers.Contains("X-App-Offline") &&
            response.Headers.GetValues("X-App-Offline").FirstOrDefault() == "true")
        {
            var isAdmin = await IsCurrentUserAdminAsync();

            if (!isAdmin)
            {
                await _tokenStorage.ClearAsync();
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await Shell.Current.GoToAsync("//offline");
                });
            }
        }

        return response;
    }

    private async Task<bool> IsCurrentUserAdminAsync()
    {
        var role = await SecureStorage.Default.GetAsync("user_role");
        return string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
    }
}
