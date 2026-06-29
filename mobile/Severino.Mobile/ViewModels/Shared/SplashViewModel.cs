using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Shared;

public partial class SplashViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;
    private readonly ITokenStorageService _tokenStorage;

    public SplashViewModel(ISeverinoApi api, ITokenStorageService tokenStorage)
    {
        _api = api;
        _tokenStorage = tokenStorage;
    }

    [RelayCommand]
    public async Task InitializeAsync()
    {
        await Task.Delay(1500);

        try
        {
            var meResponse = await _api.GetMeAsync();
            if (meResponse.IsSuccessStatusCode && meResponse.Content is not null)
            {
                var role = meResponse.Content.Role;
                await NavigateByRole(role);
                return;
            }

            var refreshToken = await _tokenStorage.GetRefreshTokenAsync();
            if (!string.IsNullOrEmpty(refreshToken))
            {
                var refreshResponse = await _api.RefreshAsync(new RefreshRequest(refreshToken));
                if (refreshResponse.IsSuccessStatusCode && refreshResponse.Content is not null)
                {
                    var auth = refreshResponse.Content;
                    await _tokenStorage.SaveTokensAsync(auth.AccessToken, auth.RefreshToken, auth.Role, auth.UserId.ToString());
                    await NavigateByRole(auth.Role);
                    return;
                }
            }
        }
        catch
        {
        }

        await _tokenStorage.ClearAsync();
        await Shell.Current.GoToAsync("//login");
    }

    private static async Task NavigateByRole(string role)
    {
        var route = role switch
        {
            "Client" => "homeClient",
            "Provider" => "homeProvider",
            "Admin" => "adminDashboard",
            _ => "//login"
        };
        await Shell.Current.GoToAsync(route);
    }
}
