using Severino.Mobile.ViewModels.Client;

namespace Severino.Mobile.Views.Client;

public partial class MyOrdersPage : ContentPage
{
    public MyOrdersPage(MyOrdersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
