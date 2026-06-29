using Severino.Mobile.ViewModels.Search;

namespace Severino.Mobile.Views.Search;

[QueryProperty(nameof(CategoryId), "categoryId")]
[QueryProperty(nameof(ServiceId), "serviceId")]
public partial class SearchPage : ContentPage
{
    public ulong CategoryId { get; set; }
    public ulong ServiceId { get; set; }

    public SearchPage(SearchViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(100);
        if (BindingContext is SearchViewModel viewModel)
        {
            await viewModel.LoadCategoriesCommand.ExecuteAsync(null);
            if (CategoryId > 0)
            {
                viewModel.SelectedCategory = viewModel.Categories.FirstOrDefault(c => c.Id == CategoryId);
            }
            if (ServiceId > 0)
            {
                viewModel.SelectedService = viewModel.Services.FirstOrDefault(s => s.Id == ServiceId);
            }
            await viewModel.UseCurrentLocationCommand.ExecuteAsync(null);
        }
    }
}
