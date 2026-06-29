using Severino.Mobile.ViewModels.Client;

namespace Severino.Mobile.Views.Client;

public partial class RegisterClientPage : ContentPage
{
    public RegisterClientPage(RegisterClientViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(100);
        if (BindingContext is RegisterClientViewModel viewModel)
        {
            await viewModel.CaptureLocationCommand.ExecuteAsync(null);
        }
    }
}
