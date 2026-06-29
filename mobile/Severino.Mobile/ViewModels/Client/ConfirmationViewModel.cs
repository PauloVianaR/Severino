using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Client;

[QueryProperty(nameof(OrderId), "orderId")]
public partial class ConfirmationViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private ulong orderId;

    [ObservableProperty]
    private OrderDetailResponse? order;

    [ObservableProperty]
    private bool isBusy;

    public ConfirmationViewModel(ISeverinoApi api)
    {
        _api = api;
    }

    partial void OnOrderIdChanged(ulong value)
    {
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var response = await _api.GetOrderAsync((long)OrderId);
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                Order = response.Content;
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

    [RelayCommand]
    private async Task ConfirmAsync()
    {
        if (Order is null) return;
        await Shell.Current.GoToAsync($"payment?orderId={Order.Id}");
    }
}
