using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Client;

public partial class HomeClientViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;
    private readonly ITokenStorageService _tokenStorage;

    [ObservableProperty]
    private string greeting = "Ola";

    [ObservableProperty]
    private List<CategoryResponse> categories = new();

    [ObservableProperty]
    private List<ProviderSearchResult> topProviders = new();

    [ObservableProperty]
    private int bannerIndex;

    [ObservableProperty]
    private bool isBusy;

    public HomeClientViewModel(ISeverinoApi api, ITokenStorageService tokenStorage)
    {
        _api = api;
        _tokenStorage = tokenStorage;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var meTask = _api.GetMeAsync();
            var catTask = _api.GetCategoriesAsync();
            var nearbyTask = _api.SearchNearbyAsync(null, null, 10, null, null, null, 1, 5);

            var meResponse = await meTask;
            if (meResponse.IsSuccessStatusCode && meResponse.Content is not null)
            {
                Greeting = $"Ola, {meResponse.Content.FullName}";
            }

            var catResponse = await catTask;
            if (catResponse.IsSuccessStatusCode && catResponse.Content is not null)
            {
                Categories = catResponse.Content;
            }

            var nearbyResponse = await nearbyTask;
            if (nearbyResponse.IsSuccessStatusCode && nearbyResponse.Content is not null)
            {
                TopProviders = nearbyResponse.Content.Items
                    ?.OrderByDescending(p => p.Rating)
                    .ThenBy(p => p.DistanceKm)
                    .Take(10)
                    .ToList() ?? new List<ProviderSearchResult>();
            }
        }
        catch
        {
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        await Shell.Current.GoToAsync("//search");
    }

    [RelayCommand]
    private async Task GoToCategoryAsync(CategoryResponse category)
    {
        await Shell.Current.GoToAsync($"servicesByCategory?categoryId={category.Id}");
    }

    [RelayCommand]
    private async Task GoToProviderAsync(ProviderSearchResult provider)
    {
        await Shell.Current.GoToAsync($"providerDetail?providerId={provider.ProviderId}");
    }

    [RelayCommand]
    private async Task NotificationsAsync()
    {
        await Shell.Current.GoToAsync("myOrders");
    }
}
