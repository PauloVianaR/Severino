using Severino.Mobile.Services;
using Severino.Mobile.Views.Admin;
using Severino.Mobile.Views.Catalog;
using Severino.Mobile.Views.Client;
using Severino.Mobile.Views.Provider;
using Severino.Mobile.Views.Search;
using Severino.Mobile.Views.Shared;

namespace Severino.Mobile;

public partial class AppShell : Shell
{
    private readonly ITokenStorageService _tokenStorage;

    public AppShell(ITokenStorageService tokenStorage)
    {
        _tokenStorage = tokenStorage;
        InitializeComponent();

        Routing.RegisterRoute("admin/configs/edit", typeof(AdminConfigEditPage));
        Routing.RegisterRoute("offline", typeof(OfflinePage));
        Routing.RegisterRoute("registerClient", typeof(RegisterClientPage));
        Routing.RegisterRoute("registerProvider", typeof(RegisterProviderPage));
        Routing.RegisterRoute("servicesByCategory", typeof(ServicesByCategoryPage));
        Routing.RegisterRoute("serviceSearch", typeof(ServiceSearchPage));
        Routing.RegisterRoute("providerDetail", typeof(ProviderDetailPage));
        Routing.RegisterRoute("homeClient", typeof(HomeClientPage));
        Routing.RegisterRoute("myOrders", typeof(MyOrdersPage));
        Routing.RegisterRoute("orderDetailClient", typeof(OrderDetailClientPage));
        Routing.RegisterRoute("serviceRequest", typeof(ServiceRequestPage));
        Routing.RegisterRoute("confirmation", typeof(ConfirmationPage));
        Routing.RegisterRoute("payment", typeof(PaymentPage));
        Routing.RegisterRoute("reviewPopup", typeof(ReviewPopupPage));
        Routing.RegisterRoute("chat", typeof(ChatPage));
        Routing.RegisterRoute("profileClient", typeof(ProfileClientPage));
        Routing.RegisterRoute("homeProvider", typeof(HomeProviderPage));
        Routing.RegisterRoute("myOrdersProvider", typeof(MyOrdersProviderPage));
        Routing.RegisterRoute("orderDetailProvider", typeof(OrderDetailProviderPage));
        Routing.RegisterRoute("addService", typeof(AddServicePage));
        Routing.RegisterRoute("reviewReceivedPopup", typeof(ReviewReceivedPopupPage));
        Routing.RegisterRoute("profileProvider", typeof(ProfileProviderPage));

        _ = ShowMenuByRoleAsync();
    }

    private async Task ShowMenuByRoleAsync()
    {
        var role = await _tokenStorage.GetRoleAsync();

        clientFlyout.IsVisible = false;
        providerFlyout.IsVisible = false;
        adminFlyout.IsVisible = false;
        clientFlyout.FlyoutDisplayOptions = FlyoutDisplayOptions.AsMultipleItems;
        providerFlyout.FlyoutDisplayOptions = FlyoutDisplayOptions.AsMultipleItems;
        adminFlyout.FlyoutDisplayOptions = FlyoutDisplayOptions.AsMultipleItems;

        if (!string.IsNullOrEmpty(role))
        {
            switch (role)
            {
                case "Client":
                    clientFlyout.IsVisible = true;
                    break;
                case "Provider":
                    providerFlyout.IsVisible = true;
                    break;
                case "Admin":
                    adminFlyout.IsVisible = true;
                    break;
            }
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        await _tokenStorage.ClearAsync();
        await Shell.Current.GoToAsync("//login");
    }
}
