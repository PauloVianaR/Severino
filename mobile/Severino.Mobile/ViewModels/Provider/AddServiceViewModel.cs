using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Provider;

public partial class AddServiceViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private List<CategoryResponse> categories = new();

    [ObservableProperty]
    private CategoryResponse? selectedCategory;

    [ObservableProperty]
    private List<ServiceResponse> services = new();

    [ObservableProperty]
    private ServiceResponse? selectedService;

    [ObservableProperty]
    private decimal customPrice;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public AddServiceViewModel(ISeverinoApi api)
    {
        _api = api;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var response = await _api.GetCategoriesAsync();
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                Categories = response.Content;
            }
            else
            {
                ErrorMessage = "Erro ao carregar categorias.";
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

    partial void OnSelectedCategoryChanged(CategoryResponse? value)
    {
        SelectedService = null;
        Services = new List<ServiceResponse>();
        if (value is not null)
        {
            _ = LoadServicesAsync(value.Id);
        }
    }

    private async Task LoadServicesAsync(ulong categoryId)
    {
        IsBusy = true;
        try
        {
            var response = await _api.GetServicesAsync((long?)categoryId, null, 1, 100);
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                Services = response.Content.Items ?? new List<ServiceResponse>();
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
    private async Task SaveAsync()
    {
        if (SelectedService is null)
        {
            await Shell.Current.DisplayAlert("Atencao", "Selecione um servico.", "OK");
            return;
        }

        IsBusy = true;
        try
        {
            var request = new AddProviderServiceRequest(SelectedService.Id, CustomPrice > 0 ? CustomPrice : null, null);
            var response = await _api.AddMyProviderServiceAsync(request);
            if (response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Sucesso", "Servico adicionado ao catalogo.", "OK");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Nao foi possivel adicionar o servico.", "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
