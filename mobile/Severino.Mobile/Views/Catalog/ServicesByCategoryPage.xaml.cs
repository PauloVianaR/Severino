using Severino.Mobile.ViewModels.Catalog;

namespace Severino.Mobile.Views.Catalog;

[QueryProperty(nameof(CategoryId), "categoryId")]
public partial class ServicesByCategoryPage : ContentPage
{
    private readonly ServicesByCategoryViewModel _vm;

    public ulong CategoryId { get; set; }

    public ServicesByCategoryPage(ServicesByCategoryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _vm = viewModel;
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        _vm.CategoryId = CategoryId;
        _vm.LoadCommand.Execute(null);
    }
}
