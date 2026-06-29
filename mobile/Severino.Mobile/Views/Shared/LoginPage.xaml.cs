using Severino.Mobile.ViewModels.Shared;

namespace Severino.Mobile.Views.Shared;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
