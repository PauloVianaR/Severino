using Severino.Mobile.ViewModels.Client;

namespace Severino.Mobile.Views.Client;

public partial class HomeClientPage : ContentPage
{
    public HomeClientPage(HomeClientViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
