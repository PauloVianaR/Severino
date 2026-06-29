using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Client;

[QueryProperty(nameof(OrderId), "orderId")]
public partial class OrderDetailClientViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private ulong orderId;

    [ObservableProperty]
    private OrderDetailResponse? order;

    [ObservableProperty]
    private bool isBusy;

    public OrderDetailClientViewModel(ISeverinoApi api)
    {
        _api = api;
    }

    partial void OnOrderIdChanged(ulong value)
    {
        _ = LoadAsync();
    }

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
            await Shell.Current.DisplayAlert("Erro", $"Erro ao carregar pedido: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ChatAsync()
    {
        await Shell.Current.GoToAsync("chat");
    }

    [RelayCommand]
    private async Task PayAsync()
    {
        if (Order is null) return;
        await Shell.Current.GoToAsync($"payment?orderId={Order.Id}");
    }

    [RelayCommand]
    private async Task ReviewAsync()
    {
        if (Order is null) return;
        await Shell.Current.GoToAsync($"reviewPopup?orderId={Order.Id}");
    }

    [RelayCommand]
    private async Task OpenDisputeAsync()
    {
        if (Order is null) return;

        var confirm = await Shell.Current.DisplayAlert(
            "Abrir disputa",
            "Deseja abrir uma disputa para este pedido?",
            "Sim",
            "Cancelar");

        if (!confirm) return;

        IsBusy = true;
        try
        {
            var response = await _api.OpenOrderDisputeAsync((long)Order.Id, new OpenDisputeRequest("Pedido com problema", Order.Notes));
            if (response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Disputa", "Disputa aberta com sucesso.", "OK");
                await LoadAsync();
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Nao foi possivel abrir a disputa.", "OK");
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
        IsBusy = true;
        try
        {
            var response = await _api.ConfirmOrderAsync((long)Order.Id);
            if (response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Sucesso", "Pedido confirmado.", "OK");
                await LoadAsync();
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Nao foi possivel confirmar o pedido.", "OK");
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
