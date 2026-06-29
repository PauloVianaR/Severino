using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Shared;

public partial class LoginViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;
    private readonly ITokenStorageService _tokenStorage;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public LoginViewModel(ISeverinoApi api, ITokenStorageService tokenStorage)
    {
        _api = api;
        _tokenStorage = tokenStorage;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Preencha email e senha.";
            return;
        }

        IsBusy = true;
        ErrorMessage = string.Empty;

        try
        {
            var response = await _api.LoginAsync(new LoginRequest(Email.Trim(), Password));
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                var auth = response.Content;
                await _tokenStorage.SaveTokensAsync(auth.AccessToken, auth.RefreshToken, auth.Role, auth.UserId.ToString());
                await NavigateByRole(auth.Role);
            }
            else
            {
                ErrorMessage = "Email ou senha invalidos.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erro ao conectar: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task GoToRegisterAsync()
    {
        await Shell.Current.GoToAsync("//registerSelector");
    }

    private static async Task NavigateByRole(string role)
    {
        if (Shell.Current is null)
        {
            return;
        }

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
