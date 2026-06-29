using Severino.Mobile.ViewModels.Provider;

namespace Severino.Mobile.Views.Provider;

public partial class RegisterProviderPage : ContentPage
{
    public RegisterProviderPage(RegisterProviderViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(100);
        if (BindingContext is RegisterProviderViewModel viewModel)
        {
            await viewModel.CaptureLocationCommand.ExecuteAsync(null);
        }
    }
}
