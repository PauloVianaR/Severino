using Severino.Mobile.ViewModels.Client;

namespace Severino.Mobile.Views.Client;

public partial class PaymentPage : ContentPage
{
    public PaymentPage(PaymentViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
