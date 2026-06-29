using Severino.Mobile.ViewModels.Shared;

namespace Severino.Mobile.Views.Shared;

public partial class ReviewReceivedPopupPage : ContentPage
{
    public ReviewReceivedPopupPage(ReviewReceivedPopupViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
