using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Provider;

[QueryProperty(nameof(OrderId), "orderId")]
public partial class OrderDetailProviderViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private ulong orderId;

    [ObservableProperty]
    private OrderDetailResponse? order;

    [ObservableProperty]
    private bool isBusy;

    public OrderDetailProviderViewModel(ISeverinoApi api)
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
    private async Task AcceptAsync()
    {
        if (Order is null) return;
        IsBusy = true;
        try
        {
            var response = await _api.AcceptOrderAsync((long)Order.Id);
            if (response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Pedido", "Pedido aceito.", "OK");
                await LoadAsync();
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Nao foi possivel aceitar o pedido.", "OK");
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
    private async Task StartAsync()
    {
        if (Order is null) return;
        IsBusy = true;
        try
        {
            var response = await _api.StartOrderAsync((long)Order.Id);
            if (response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Pedido", "Servico iniciado.", "OK");
                await LoadAsync();
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Nao foi possivel iniciar o servico.", "OK");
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
    private async Task CompleteAsync()
    {
        if (Order is null) return;
        IsBusy = true;
        try
        {
            var response = await _api.CompleteOrderAsync((long)Order.Id);
            if (response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Pedido", "Servico finalizado.", "OK");
                await LoadAsync();
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Nao foi possivel finalizar o servico.", "OK");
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
    private async Task ChatAsync()
    {
        await Shell.Current.GoToAsync("chat");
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
}
