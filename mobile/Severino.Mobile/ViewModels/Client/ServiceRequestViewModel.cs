using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Client;

[QueryProperty(nameof(ProviderServiceId), "providerServiceId")]
public partial class ServiceRequestViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private ulong providerServiceId;

    [ObservableProperty]
    private string category = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private string address = string.Empty;

    [ObservableProperty]
    private DateTime? scheduledDate;

    [ObservableProperty]
    private bool isBusy;

    public ServiceRequestViewModel(ISeverinoApi api)
    {
        _api = api;
    }

    [RelayCommand]
    private async Task RequestAsync()
    {
        if (ProviderServiceId == 0)
        {
            await Shell.Current.DisplayAlert("Atenção", "Nenhum serviço selecionado.", "OK");
            return;
        }

        IsBusy = true;
        try
        {
            var request = new CreateOrderRequest(ProviderServiceId, ScheduledDate, Description);
            var response = await _api.CreateOrderAsync(request);
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                var order = response.Content;
                await Shell.Current.GoToAsync($"confirmation?orderId={order.Id}");
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Nao foi possivel criar o pedido.", "OK");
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
