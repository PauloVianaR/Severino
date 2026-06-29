using Severino.Mobile.ViewModels.Catalog;

namespace Severino.Mobile.Views.Catalog;

public partial class ProviderCatalogPage : ContentPage
{
    public ProviderCatalogPage(ProviderCatalogViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ProviderCatalogViewModel vm)
            vm.LoadCommand.Execute(null);
    }
}
