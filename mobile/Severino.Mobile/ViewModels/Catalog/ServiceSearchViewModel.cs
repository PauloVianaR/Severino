using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Catalog;

public partial class ServiceSearchViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private string search = string.Empty;

    [ObservableProperty]
    private List<ServiceResponse> results = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public ServiceSearchViewModel(ISeverinoApi api)
    {
        _api = api;
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var response = await _api.GetServicesAsync(null, Search, 1, 50);
            if (response.IsSuccessStatusCode && response.Content is not null)
                Results = response.Content.Items;
            else
                ErrorMessage = "Erro ao buscar servicos.";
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
    private async Task AddAsync(ServiceResponse service)
    {
        var request = new AddProviderServiceRequest(service.Id, service.BasePrice, null);
        var response = await _api.AddMyProviderServiceAsync(request);
        if (response.IsSuccessStatusCode)
            await Shell.Current.DisplayAlert("Sucesso", "Servico adicionado ao catalogo.", "OK");
        else
            ErrorMessage = "Erro ao adicionar servico.";
    }
}
