using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Catalog;

public partial class ProviderCatalogViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private List<ProviderServiceResponse> items = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public ProviderCatalogViewModel(ISeverinoApi api)
    {
        _api = api;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var response = await _api.GetMyProviderServicesAsync();
            if (response.IsSuccessStatusCode && response.Content is not null)
                Items = response.Content;
            else
                ErrorMessage = "Erro ao carregar catalogo.";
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
    private async Task ToggleActiveAsync(ProviderServiceResponse item)
    {
        var request = new UpdateProviderServiceRequest(item.CustomPrice, item.CustomRadiusKm, !item.IsActive);
        var response = await _api.UpdateMyProviderServiceAsync((long)item.Id, request);
        if (response.IsSuccessStatusCode)
            await LoadAsync();
        else
            ErrorMessage = "Erro ao atualizar status.";
    }

    [RelayCommand]
    private async Task DeleteAsync(ProviderServiceResponse item)
    {
        var response = await _api.DeleteMyProviderServiceAsync((long)item.Id);
        if (response.IsSuccessStatusCode)
            await LoadAsync();
        else
            ErrorMessage = "Erro ao remover servico.";
    }

    [RelayCommand]
    private async Task AddServiceAsync()
    {
        await Shell.Current.GoToAsync("addService");
    }
}
