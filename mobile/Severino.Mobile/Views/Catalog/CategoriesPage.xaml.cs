using Severino.Mobile.ViewModels.Catalog;

namespace Severino.Mobile.Views.Catalog;

public partial class CategoriesPage : ContentPage
{
    public CategoriesPage(CategoriesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is CategoriesViewModel vm)
            vm.LoadCommand.Execute(null);
    }
}
