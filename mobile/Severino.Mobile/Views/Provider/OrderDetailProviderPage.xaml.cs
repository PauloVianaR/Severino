using Severino.Mobile.ViewModels.Provider;

namespace Severino.Mobile.Views.Provider;

public partial class OrderDetailProviderPage : ContentPage
{
    public OrderDetailProviderPage(OrderDetailProviderViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
