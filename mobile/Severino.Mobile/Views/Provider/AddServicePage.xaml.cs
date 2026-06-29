using Severino.Mobile.ViewModels.Provider;

namespace Severino.Mobile.Views.Provider;

public partial class AddServicePage : ContentPage
{
    public AddServicePage(AddServiceViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private void OnAppearing(object sender, EventArgs e)
    {
        if (BindingContext is AddServiceViewModel vm)
        {
            vm.LoadCommand.Execute(null);
        }
    }
}
