namespace Severino.Mobile.Views.Shared;

public partial class OfflinePage : ContentPage
{
    public OfflinePage()
    {
        InitializeComponent();
    }

    private async void OnRetryClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//login");
    }
}
