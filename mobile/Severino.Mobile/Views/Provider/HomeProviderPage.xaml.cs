using Severino.Mobile.ViewModels.Provider;

namespace Severino.Mobile.Views.Provider;

public partial class HomeProviderPage : ContentPage
{
    public HomeProviderPage(HomeProviderViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
