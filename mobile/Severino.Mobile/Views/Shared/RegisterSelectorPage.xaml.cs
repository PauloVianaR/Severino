using Severino.Mobile.ViewModels.Shared;

namespace Severino.Mobile.Views.Shared;

public partial class RegisterSelectorPage : ContentPage
{
    public RegisterSelectorPage(RegisterSelectorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
