using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Client;

public partial class MyOrdersViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private List<OrderResponse> orders = new();

    [ObservableProperty]
    private int selectedTab;

    [ObservableProperty]
    private bool isBusy;

    public List<OrderResponse> PendingOrders => Orders.Where(o => o.Status == "pending").ToList();
    public List<OrderResponse> InProgressOrders => Orders.Where(o => o.Status == "accepted" || o.Status == "in_progress").ToList();
    public List<OrderResponse> CompletedOrders => Orders.Where(o => o.Status == "completed" || o.Status == "confirmed").ToList();

    public MyOrdersViewModel(ISeverinoApi api)
    {
        _api = api;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var response = await _api.GetOrdersAsync(null, 1, 50);
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                Orders = response.Content.Items ?? new List<OrderResponse>();
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro ao carregar pedidos: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task GoToDetailAsync(OrderResponse order)
    {
        await Shell.Current.GoToAsync($"orderDetailClient?orderId={order.Id}");
    }
}
