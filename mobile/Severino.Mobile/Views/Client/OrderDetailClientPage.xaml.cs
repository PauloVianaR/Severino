using Severino.Mobile.ViewModels.Client;

namespace Severino.Mobile.Views.Client;

public partial class OrderDetailClientPage : ContentPage
{
    public OrderDetailClientPage(OrderDetailClientViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
