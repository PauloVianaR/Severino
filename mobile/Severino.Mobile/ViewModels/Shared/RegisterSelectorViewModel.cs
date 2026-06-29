using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Severino.Mobile.ViewModels.Shared;

public partial class RegisterSelectorViewModel : ObservableObject
{
    [RelayCommand]
    private async Task RegisterAsClientAsync()
    {
        await Shell.Current.GoToAsync("registerClient");
    }

    [RelayCommand]
    private async Task RegisterAsProviderAsync()
    {
        await Shell.Current.GoToAsync("registerProvider");
    }

    [RelayCommand]
    private async Task GoBackToLoginAsync()
    {
        await Shell.Current.GoToAsync("//login");
    }
}
