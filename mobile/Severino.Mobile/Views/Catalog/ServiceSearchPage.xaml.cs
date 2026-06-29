using Severino.Mobile.ViewModels.Catalog;

namespace Severino.Mobile.Views.Catalog;

[QueryProperty(nameof(SearchTerm), "search")]
public partial class ServiceSearchPage : ContentPage
{
    private readonly ServiceSearchViewModel _vm;

    public string SearchTerm { get; set; } = string.Empty;

    public ServiceSearchPage(ServiceSearchViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _vm = viewModel;
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        _vm.Search = SearchTerm;
        _vm.SearchCommand.Execute(null);
    }
}
