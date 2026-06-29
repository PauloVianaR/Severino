using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Provider;

public partial class RegisterProviderViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;
    private readonly ITokenStorageService _tokenStorage;
    private readonly ILocationCaptureService _locationCaptureService;

    [ObservableProperty] private string fullName = string.Empty;
    [ObservableProperty] private string email = string.Empty;
    [ObservableProperty] private string password = string.Empty;
    [ObservableProperty] private string phone = string.Empty;
    [ObservableProperty] private string primaryDocument = string.Empty;
    [ObservableProperty] private string description = string.Empty;
    [ObservableProperty] private decimal serviceRadiusKm = 10;
    [ObservableProperty] private string street = string.Empty;
    [ObservableProperty] private string number = string.Empty;
    [ObservableProperty] private string complement = string.Empty;
    [ObservableProperty] private string district = string.Empty;
    [ObservableProperty] private string city = string.Empty;
    [ObservableProperty] private string state = string.Empty;
    [ObservableProperty] private string zipCode = string.Empty;
    [ObservableProperty] private string errorMessage = string.Empty;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private decimal? latitude;
    [ObservableProperty] private decimal? longitude;

    public RegisterProviderViewModel(ISeverinoApi api, ITokenStorageService tokenStorage, ILocationCaptureService locationCaptureService)
    {
        _api = api;
        _tokenStorage = tokenStorage;
        _locationCaptureService = locationCaptureService;
    }

    [RelayCommand]
    private async Task CaptureLocationAsync()
    {
        var (latitude, longitude, errorMessage) = await _locationCaptureService.CaptureCurrentLocationAsync();
        if (latitude.HasValue && longitude.HasValue)
        {
            Latitude = latitude;
            Longitude = longitude;
            ErrorMessage = string.Empty;
            return;
        }

        ErrorMessage = errorMessage ?? string.Empty;
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Nome, email e senha sao obrigatorios.";
            return;
        }

        if (Password.Length < 8)
        {
            ErrorMessage = "Senha deve ter no minimo 8 caracteres.";
            return;
        }

        IsBusy = true;
        ErrorMessage = string.Empty;

        try
        {
            AddressRequest? address = null;
            if (!string.IsNullOrWhiteSpace(Street) && !string.IsNullOrWhiteSpace(City))
            {
                address = new AddressRequest(Street, Number, Complement, District, City, State, ZipCode, Latitude, Longitude);
            }

            var request = new RegisterProviderRequest(
                FullName,
                Email.Trim(),
                Password,
                string.IsNullOrWhiteSpace(Phone) ? null : Phone,
                string.IsNullOrWhiteSpace(PrimaryDocument) ? null : PrimaryDocument,
                string.IsNullOrWhiteSpace(Description) ? null : Description,
                ServiceRadiusKm,
                address);

            var response = await _api.RegisterProviderAsync(request);
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                var auth = response.Content;
                await _tokenStorage.SaveTokensAsync(auth.AccessToken, auth.RefreshToken, auth.Role, auth.UserId.ToString());
                if (Shell.Current is not null)
                {
                    await Shell.Current.GoToAsync("homeProvider");
                }
            }
            else
            {
                var error = response.Error?.Content ?? "Erro ao cadastrar.";
                ErrorMessage = error;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erro: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
