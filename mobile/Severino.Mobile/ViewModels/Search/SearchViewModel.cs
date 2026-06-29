using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Search;

public partial class SearchViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;
    private readonly ILocationCaptureService _locationCaptureService;

    [ObservableProperty]
    private List<CategoryResponse> categories = new();

    [ObservableProperty]
    private CategoryResponse? selectedCategory;

    [ObservableProperty]
    private List<ServiceResponse> services = new();

    [ObservableProperty]
    private ServiceResponse? selectedService;

    [ObservableProperty]
    private decimal maxDistance = 10m;

    [ObservableProperty]
    private string minPriceText = string.Empty;

    [ObservableProperty]
    private string maxPriceText = string.Empty;

    [ObservableProperty]
    private int minRating = 0;

    [ObservableProperty]
    private decimal? latitude = -23.5505m;

    [ObservableProperty]
    private decimal? longitude = -46.6333m;

    [ObservableProperty]
    private ObservableCollection<ProviderSearchResult> results = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool hasResults;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private string pageTitle = "Buscar Prestadores";

    [ObservableProperty]
    private int currentPage = 1;

    [ObservableProperty]
    private int totalPages = 0;

    public SearchViewModel(ISeverinoApi api, ILocationCaptureService locationCaptureService)
    {
        _api = api;
        _locationCaptureService = locationCaptureService;
    }

    [RelayCommand]
    private async Task LoadCategoriesAsync()
    {
        IsBusy = true;
        try
        {
            var response = await _api.GetCategoriesAsync();
            if (response.IsSuccessStatusCode && response.Content is not null)
                Categories = response.Content;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erro ao carregar categorias: {ex.Message}";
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
                Services = response.Content.Items;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erro ao carregar servicos: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;
        Results.Clear();
        try
        {
            var minPrice = string.IsNullOrWhiteSpace(MinPriceText) ? null : (decimal?)decimal.Parse(MinPriceText);
            var maxPrice = string.IsNullOrWhiteSpace(MaxPriceText) ? null : (decimal?)decimal.Parse(MaxPriceText);
            var minRatingValue = MinRating > 0 ? (decimal?)MinRating : null;

            var response = await _api.SearchServicesAsync(
                (long?)SelectedCategory?.Id,
                (long?)SelectedService?.Id,
                Latitude ?? 0m,
                Longitude ?? 0m,
                MaxDistance,
                minPrice,
                maxPrice,
                minRatingValue,
                CurrentPage,
                20);

            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                foreach (var item in response.Content.Items)
                    Results.Add(item);

                HasResults = Results.Count > 0;
                TotalPages = (int)Math.Ceiling((double)response.Content.TotalCount / response.Content.PageSize);
            }
            else
            {
                ErrorMessage = "Erro ao buscar prestadores.";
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
    private async Task SearchNearbyAsync()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;
        Results.Clear();
        try
        {
            var minPrice = string.IsNullOrWhiteSpace(MinPriceText) ? null : (decimal?)decimal.Parse(MinPriceText);
            var maxPrice = string.IsNullOrWhiteSpace(MaxPriceText) ? null : (decimal?)decimal.Parse(MaxPriceText);
            var minRatingValue = MinRating > 0 ? (decimal?)MinRating : null;

            var response = await _api.SearchNearbyAsync(
                (long?)SelectedCategory?.Id,
                (long?)SelectedService?.Id,
                MaxDistance,
                minPrice,
                maxPrice,
                minRatingValue,
                CurrentPage,
                20);

            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                foreach (var item in response.Content.Items)
                    Results.Add(item);

                HasResults = Results.Count > 0;
                TotalPages = (int)Math.Ceiling((double)response.Content.TotalCount / response.Content.PageSize);
            }
            else
            {
                ErrorMessage = "Erro ao buscar proximos.";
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
    private async Task SelectProviderAsync(ProviderSearchResult provider)
    {
        var parameters = new Dictionary<string, object>
        {
            { "providerId", provider.ProviderId },
            { "lat", Latitude ?? 0m },
            { "lng", Longitude ?? 0m }
        };
        await Shell.Current.GoToAsync("providerDetail", parameters);
    }

    [RelayCommand]
    private async Task UseCurrentLocationAsync()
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
    private void NextPage()
    {
        if (CurrentPage < TotalPages)
        {
            CurrentPage++;
            _ = SearchAsync();
        }
    }

    [RelayCommand]
    private void PreviousPage()
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            _ = SearchAsync();
        }
    }
}
