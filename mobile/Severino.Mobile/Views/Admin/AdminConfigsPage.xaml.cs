using Severino.Mobile.ViewModels.Admin;
using Severino.Mobile.Services;

namespace Severino.Mobile.Views.Admin;

public partial class AdminConfigsPage : ContentPage
{
    public AdminConfigsPage(AdminConfigsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is AdminConfigsViewModel vm)
        {
            vm.LoadConfigsCommand.Execute(null);
        }
    }

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (BindingContext is not AdminConfigsViewModel viewModel)
        {
            return;
        }

        if (e.CurrentSelection.FirstOrDefault() is ConfigItemDto config)
        {
            viewModel.NavigateToEditCommand.Execute(config);
        }

        if (sender is CollectionView collectionView)
        {
            collectionView.SelectedItem = null;
        }
    }
}
