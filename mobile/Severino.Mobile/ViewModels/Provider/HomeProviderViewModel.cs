using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Provider;

public partial class HomeProviderViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private string greeting = "Ola, Prestador";

    [ObservableProperty]
    private int newOrdersCount;

    [ObservableProperty]
    private int todayOrdersCount;

    [ObservableProperty]
    private decimal todayRevenue;

    [ObservableProperty]
    private List<OrderResponse> recentOrders = new();

    [ObservableProperty]
    private bool isBusy;

    public HomeProviderViewModel(ISeverinoApi api)
    {
        _api = api;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var profileTask = _api.GetProfileAsync();
            var pendingTask = _api.GetOrdersAsync("pending", 1, 50);
            var inProgressTask = _api.GetOrdersAsync("in_progress", 1, 50);

            var profileResponse = await profileTask;
            if (profileResponse.IsSuccessStatusCode && profileResponse.Content is not null)
            {
                var p = profileResponse.Content;
                Greeting = $"Ola, {p.FullName}";
            }

            var pendingResponse = await pendingTask;
            if (pendingResponse.IsSuccessStatusCode && pendingResponse.Content is not null)
            {
                var pending = pendingResponse.Content.Items ?? new List<OrderResponse>();
                NewOrdersCount = pending.Count;
                RecentOrders = pending.Take(5).ToList();
            }

            var inProgressResponse = await inProgressTask;
            if (inProgressResponse.IsSuccessStatusCode && inProgressResponse.Content is not null)
            {
                var items = inProgressResponse.Content.Items ?? new List<OrderResponse>();
                TodayOrdersCount = items.Count;
                var today = DateTime.UtcNow.Date;
                TodayRevenue = items
                    .Where(o => o.CreatedAt.Date == today)
                    .Sum(o => o.TotalPrice);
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
    private async Task GoToOrdersAsync()
    {
        await Shell.Current.GoToAsync("myOrdersProvider");
    }

    [RelayCommand]
    private async Task GoToCatalogAsync()
    {
        await Shell.Current.GoToAsync("providerCatalog");
    }

    [RelayCommand]
    private async Task GoToProfileAsync()
    {
        await Shell.Current.GoToAsync("profileProvider");
    }
}
