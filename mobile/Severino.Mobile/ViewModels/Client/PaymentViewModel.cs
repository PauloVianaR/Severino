using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Client;

[QueryProperty(nameof(OrderId), "orderId")]
public partial class PaymentViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private ulong orderId;

    [ObservableProperty]
    private string method = "Cartão de crédito";

    [ObservableProperty]
    private decimal amount;

    [ObservableProperty]
    private bool isBusy;

    public PaymentViewModel(ISeverinoApi api)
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
        try
        {
            var response = await _api.GetOrderAsync((long)OrderId);
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                Amount = response.Content.FinalAmount ?? response.Content.BaseAmount;
            }
        }
        catch { }
    }

    [RelayCommand]
    private async Task PayAsync()
    {
        IsBusy = true;
        try
        {
            var request = new CreatePaymentRequest(OrderId, Method, null);
            var response = await _api.CreatePaymentAsync(request);
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                await Shell.Current.DisplayAlert("Pagamento", "Pagamento processado com sucesso!", "OK");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Nao foi possivel processar o pagamento.", "OK");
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
