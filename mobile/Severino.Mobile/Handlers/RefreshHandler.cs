using System.Net;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.Handlers;

public class RefreshHandler : DelegatingHandler
{
    private readonly ITokenStorageService _tokenStorage;
    private readonly ISeverinoApi _api;
    private static readonly SemaphoreSlim _semaphore = new(1, 1);

    public RefreshHandler(ITokenStorageService tokenStorage, ISeverinoApi api)
    {
        _tokenStorage = tokenStorage;
        _api = api;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;

        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            var refreshToken = await _tokenStorage.GetRefreshTokenAsync();
            if (string.IsNullOrEmpty(refreshToken))
            {
                await NavigateToLogin();
                return response;
            }

            var refreshResponse = await _api.RefreshAsync(new RefreshRequest(refreshToken));
            if (refreshResponse.IsSuccessStatusCode && refreshResponse.Content is not null)
            {
                var auth = refreshResponse.Content;
                await _tokenStorage.SaveTokensAsync(auth.AccessToken, auth.RefreshToken, auth.Role, auth.UserId.ToString());
                var newRequest = await CloneRequest(request);
                newRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", auth.AccessToken);
                return await base.SendAsync(newRequest, cancellationToken);
            }
            else
            {
                await _tokenStorage.ClearAsync();
                await NavigateToLogin();
                return response;
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private static async Task<HttpRequestMessage> CloneRequest(HttpRequestMessage original)
    {
        var clone = new HttpRequestMessage(original.Method, original.RequestUri);
        if (original.Content is not null)
        {
            var content = await original.Content.ReadAsByteArrayAsync();
            clone.Content = new ByteArrayContent(content);
            if (original.Content.Headers.ContentType is not null)
                clone.Content.Headers.ContentType = original.Content.Headers.ContentType;
        }
        foreach (var header in original.Headers)
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        return clone;
    }

    private static Task NavigateToLogin()
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Shell.Current.GoToAsync("//login");
        });
        return Task.CompletedTask;
    }
}
