using Severino.Mobile.ViewModels.Client;

namespace Severino.Mobile.Views.Client;

public partial class ServiceRequestPage : ContentPage
{
    public ServiceRequestPage(ServiceRequestViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
