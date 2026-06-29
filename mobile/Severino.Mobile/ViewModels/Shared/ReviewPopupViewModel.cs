using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Shared;

[QueryProperty(nameof(OrderId), "orderId")]
public partial class ReviewPopupViewModel : ObservableObject
{
    private readonly ISeverinoApi _api;

    [ObservableProperty]
    private ulong orderId;

    [ObservableProperty]
    private int rating = 5;

    [ObservableProperty]
    private string comment = string.Empty;

    public ReviewPopupViewModel(ISeverinoApi api)
    {
        _api = api;
    }

    [RelayCommand]
    private async Task SubmitAsync()
    {
        if (OrderId == 0)
        {
            await Shell.Current.DisplayAlert("Erro", "Pedido invalido.", "OK");
            return;
        }

        if (Rating < 1 || Rating > 5)
        {
            await Shell.Current.DisplayAlert("Atencao", "A avaliacao deve ser entre 1 e 5 estrelas.", "OK");
            return;
        }

        try
        {
            var request = new CreateReviewRequest(OrderId, Rating, Comment);
            var response = await _api.CreateReviewAsync(request);
            if (response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Sucesso", "Avaliacao enviada com sucesso!", "OK");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Nao foi possivel enviar a avaliacao.", "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}
