using Severino.Mobile.ViewModels.Admin;

namespace Severino.Mobile.Views.Admin;

public partial class AdminConfigEditPage : ContentPage
{
    public AdminConfigEditPage(AdminConfigEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
