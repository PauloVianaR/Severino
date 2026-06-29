using Severino.Mobile.ViewModels.Client;

namespace Severino.Mobile.Views.Client;

public partial class ProfileClientPage : ContentPage
{
    public ProfileClientPage(ProfileClientViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ProfileClientViewModel viewModel)
        {
            viewModel.AppearCommand.Execute(null);
        }
    }
}
