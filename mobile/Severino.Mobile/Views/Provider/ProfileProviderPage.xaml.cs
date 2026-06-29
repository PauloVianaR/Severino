using Severino.Mobile.ViewModels.Provider;

namespace Severino.Mobile.Views.Provider;

public partial class ProfileProviderPage : ContentPage
{
    public ProfileProviderPage(ProfileProviderViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ProfileProviderViewModel viewModel)
        {
            viewModel.AppearCommand.Execute(null);
        }
    }
}
