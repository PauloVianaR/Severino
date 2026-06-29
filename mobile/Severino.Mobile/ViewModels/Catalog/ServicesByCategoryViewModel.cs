using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Catalog;

public partial class ServicesByCategoryViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private ulong categoryId;

    [ObservableProperty]
    private string categoryName = string.Empty;

    [ObservableProperty]
    private List<ServiceResponse> services = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public ServicesByCategoryViewModel(ISeverinoApi api)
    {
        _api = api;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (CategoryId == 0) return;
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var catResponse = await _api.GetCategoryAsync((long)CategoryId);
            if (catResponse.IsSuccessStatusCode && catResponse.Content is not null)
            {
                CategoryName = catResponse.Content.Name;
                Services = catResponse.Content.Services ?? new List<ServiceResponse>();
            }
            else
            {
                ErrorMessage = "Erro ao carregar servicos.";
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

    [RelayCommand]
    private async Task AddToCatalogAsync(ServiceResponse service)
    {
        await Shell.Current.GoToAsync($"//search?categoryId={service.CategoryId}&serviceId={service.Id}");
    }
}
