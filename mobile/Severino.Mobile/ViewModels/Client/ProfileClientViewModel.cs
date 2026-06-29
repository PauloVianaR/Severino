using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Client;

public partial class ProfileClientViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;
    private readonly ITokenStorageService _tokenStorage;
    private readonly ILocationCaptureService _locationCaptureService;

    [ObservableProperty]
    private string fullName = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private decimal? latitude;

    [ObservableProperty]
    private decimal? longitude;

    public ProfileClientViewModel(ISeverinoApi api, ITokenStorageService tokenStorage, ILocationCaptureService locationCaptureService)
    {
        _api = api;
        _tokenStorage = tokenStorage;
        _locationCaptureService = locationCaptureService;
    }

    [RelayCommand]
    private async Task AppearAsync()
    {
        IsBusy = true;
        try
        {
            var response = await _api.GetProfileAsync();
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                var p = response.Content;
                FullName = p.FullName;
                Email = p.Email;
                Phone = p.Phone ?? string.Empty;
                Latitude = p.Latitude;
                Longitude = p.Longitude;
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Nao foi possivel carregar o perfil. Verifique sua conexao.", "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro ao carregar perfil: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task MyOrdersAsync()
    {
        await Shell.Current.GoToAsync("myOrders");
    }

    [RelayCommand]
    private async Task EditProfileAsync()
    {
        var name = await Shell.Current.DisplayPromptAsync("Editar Perfil", "Nome:", initialValue: FullName);
        if (string.IsNullOrWhiteSpace(name)) return;

        var phoneInput = await Shell.Current.DisplayPromptAsync("Editar Perfil", "Telefone:", initialValue: Phone);
        if (phoneInput is null) return;

        FullName = name;
        Phone = phoneInput;

        var request = new UpdateProfileRequest(
            FullName, Phone, null, null, null, null, Latitude, Longitude, null, null);

        try
        {
            var response = await _api.UpdateProfileAsync(request);
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                await Shell.Current.DisplayAlert("Sucesso", "Perfil atualizado com sucesso.", "OK");
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Nao foi possivel atualizar o perfil.", "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro ao atualizar perfil: {ex.Message}", "OK");
        }
    }

    [RelayCommand]
    private async Task CaptureLocationAsync()
    {
        var (lat, lng, error) = await _locationCaptureService.CaptureCurrentLocationAsync();
        if (lat.HasValue && lng.HasValue)
        {
            Latitude = lat;
            Longitude = lng;
            await Shell.Current.DisplayAlert("Sucesso", $"Localizacao capturada: {lat:F6}, {lng:F6}", "OK");
        }
        else
        {
            await Shell.Current.DisplayAlert("Erro", error ?? "Nao foi possivel capturar a localizacao.", "OK");
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        IsBusy = true;
        try
        {
            var refreshToken = await _tokenStorage.GetRefreshTokenAsync();
            if (!string.IsNullOrEmpty(refreshToken))
            {
                await _api.LogoutAsync(new RefreshRequest(refreshToken));
            }
        }
        catch { }
        finally
        {
            await _tokenStorage.ClearAsync();
            IsBusy = false;
            await Shell.Current.GoToAsync("//login");
        }
    }
}
