using Severino.Mobile.ViewModels.Provider;

namespace Severino.Mobile.Views.Provider;

public partial class MyOrdersProviderPage : ContentPage
{
    public MyOrdersProviderPage(MyOrdersProviderViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
