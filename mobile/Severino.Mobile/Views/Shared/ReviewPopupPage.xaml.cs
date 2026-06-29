using Severino.Mobile.ViewModels.Shared;

namespace Severino.Mobile.Views.Shared;

public partial class ReviewPopupPage : ContentPage
{
    public ReviewPopupPage(ReviewPopupViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
