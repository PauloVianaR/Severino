using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Severino.Mobile.ViewModels.Shared;

public partial class ReviewReceivedPopupViewModel : ObservableObject
{
    [ObservableProperty]
    private string clientName = "Cliente A";

    [ObservableProperty]
    private int rating = 5;

    [ObservableProperty]
    private string comment = "Excelente trabalho!";

    [RelayCommand]
    private async Task CloseAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
