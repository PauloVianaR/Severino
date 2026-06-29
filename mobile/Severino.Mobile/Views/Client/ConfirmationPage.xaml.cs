using Severino.Mobile.ViewModels.Client;

namespace Severino.Mobile.Views.Client;

public partial class ConfirmationPage : ContentPage
{
    public ConfirmationPage(ConfirmationViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
