using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Search;

public partial class ProviderDetailViewModel : ObservableObject, IQueryAttributable
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private ulong providerId;

    [ObservableProperty]
    private ProviderDetailResponse? provider;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private decimal? clientLatitude;

    [ObservableProperty]
    private decimal? clientLongitude;

    public ProviderDetailViewModel(ISeverinoApi api)
    {
        _api = api;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("providerId", out var pid) && pid is ulong id)
            ProviderId = id;
        if (query.TryGetValue("lat", out var lat))
            ClientLatitude = Convert.ToDecimal(lat);
        if (query.TryGetValue("lng", out var lng))
            ClientLongitude = Convert.ToDecimal(lng);

        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var response = await _api.GetProviderDetailAsync((long)ProviderId, ClientLatitude, ClientLongitude);
            if (response.IsSuccessStatusCode && response.Content is not null)
                Provider = response.Content;
            else
                ErrorMessage = "Erro ao carregar detalhes.";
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

    [RelayCommand]
    private async Task RequestServiceAsync(ProviderServiceDetailItem service)
    {
        await Shell.Current.GoToAsync($"serviceRequest?providerServiceId={service.ServiceId}");
    }
}
