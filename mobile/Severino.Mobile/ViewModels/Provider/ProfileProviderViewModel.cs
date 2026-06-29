using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Provider;

public partial class ProfileProviderViewModel : ObservableObject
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
    private string description = string.Empty;

    [ObservableProperty]
    private decimal rating;

    [ObservableProperty]
    private int totalReviews;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private decimal? latitude;

    [ObservableProperty]
    private decimal? longitude;

    public ProfileProviderViewModel(ISeverinoApi api, ITokenStorageService tokenStorage, ILocationCaptureService locationCaptureService)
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
                Description = p.Description ?? string.Empty;
                Rating = p.AverageRating ?? 0m;
                TotalReviews = p.TotalReviews ?? 0;
                Latitude = p.Latitude;
                Longitude = p.Longitude;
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
    private async Task MyServicesAsync()
    {
        await Shell.Current.GoToAsync("providerCatalog");
    }

    [RelayCommand]
    private async Task CaptureLocationAsync()
    {
        var (capturedLatitude, capturedLongitude, errorMessage) = await _locationCaptureService.CaptureCurrentLocationAsync();
        if (capturedLatitude.HasValue && capturedLongitude.HasValue)
        {
            Latitude = capturedLatitude;
            Longitude = capturedLongitude;
            await Shell.Current.DisplayAlert("Sucesso", $"Localizacao capturada: {capturedLatitude:F6}, {capturedLongitude:F6}", "OK");
        }
        else
        {
            await Shell.Current.DisplayAlert("Erro", errorMessage ?? "Nao foi possivel capturar a localizacao.", "OK");
        }
    }

    [RelayCommand]
    private async Task EditProfileAsync()
    {
        var name = await Shell.Current.DisplayPromptAsync("Editar Perfil", "Nome:", initialValue: FullName);
        if (string.IsNullOrWhiteSpace(name)) return;

        var phoneInput = await Shell.Current.DisplayPromptAsync("Editar Perfil", "Telefone:", initialValue: Phone);
        if (phoneInput is null) return;

        var descriptionInput = await Shell.Current.DisplayPromptAsync("Editar Perfil", "Descricao:", initialValue: Description);
        if (descriptionInput is null) return;

        FullName = name;
        Phone = phoneInput;
        Description = descriptionInput;

        var request = new UpdateProfileRequest(
            FullName,
            Phone,
            null,
            null,
            null,
            Description,
            Latitude,
            Longitude,
            null,
            null);

        try
        {
            var response = await _api.UpdateProfileAsync(request);
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                Description = response.Content.Description ?? Description;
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
            if (Shell.Current is not null)
            {
                await Shell.Current.GoToAsync("//login");
            }
        }
    }
}
