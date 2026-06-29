using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Catalog;

public partial class CategoriesViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private List<CategoryResponse> categories = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public CategoriesViewModel(ISeverinoApi api)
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
            var response = await _api.GetCategoriesAsync();
            if (response.IsSuccessStatusCode && response.Content is not null)
                Categories = response.Content;
            else
                ErrorMessage = "Erro ao carregar categorias.";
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
    private async Task SelectCategoryAsync(CategoryResponse category)
    {
        var param = new Dictionary<string, object> { { "categoryId", category.Id } };
        await Shell.Current.GoToAsync("servicesByCategory", param);
    }
}
