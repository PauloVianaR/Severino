using Severino.Mobile.ViewModels.Shared;

namespace Severino.Mobile.Views.Shared;

public partial class SplashPage : ContentPage
{
    public SplashPage(SplashViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is SplashViewModel vm)
        {
            await vm.InitializeAsync();
        }
    }
}
