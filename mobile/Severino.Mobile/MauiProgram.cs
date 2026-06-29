using Microsoft.Extensions.Logging;
using Refit;
using Severino.Mobile.Handlers;
using Severino.Mobile.Services;
using Severino.Mobile.ViewModels.Admin;
using Severino.Mobile.ViewModels.Catalog;
using Severino.Mobile.ViewModels.Client;
using Severino.Mobile.ViewModels.Provider;
using Severino.Mobile.ViewModels.Search;
using Severino.Mobile.ViewModels.Shared;
using Severino.Mobile.Views.Admin;
using Severino.Mobile.Views.Catalog;
using Severino.Mobile.Views.Client;
using Severino.Mobile.Views.Provider;
using Severino.Mobile.Views.Search;
using Severino.Mobile.Views.Shared;

namespace Severino.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<ITokenStorageService, SecureTokenStorageService>();
        builder.Services.AddSingleton<ILocationCaptureService, LocationCaptureService>();
        builder.Services.AddTransient<AuthHandler>();
        builder.Services.AddTransient<AppOnlineHandler>();

        builder.Services
            .AddRefitClient<ISeverinoApi>()
            .ConfigureHttpClient(client => client.BaseAddress = new Uri("http://localhost:5000"))
            .AddHttpMessageHandler<AuthHandler>()
            .AddHttpMessageHandler<AppOnlineHandler>();

        builder.Services
            .AddRefitClient<ISeverinoAdminApi>()
            .ConfigureHttpClient(client => client.BaseAddress = new Uri("http://localhost:5000"))
            .AddHttpMessageHandler<AuthHandler>()
            .AddHttpMessageHandler<AppOnlineHandler>();

        builder.Services.AddTransient<SplashViewModel>();
        builder.Services.AddTransient<SplashPage>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterSelectorViewModel>();
        builder.Services.AddTransient<RegisterClientViewModel>();
        builder.Services.AddTransient<RegisterProviderViewModel>();
        builder.Services.AddTransient<AdminConfigsViewModel>();
        builder.Services.AddTransient<AdminConfigEditViewModel>();
        builder.Services.AddTransient<CategoriesViewModel>();
        builder.Services.AddTransient<ServicesByCategoryViewModel>();
        builder.Services.AddTransient<ProviderCatalogViewModel>();
        builder.Services.AddTransient<ServiceSearchViewModel>();
        builder.Services.AddTransient<SearchViewModel>();
        builder.Services.AddTransient<ProviderDetailViewModel>();
        builder.Services.AddTransient<HomeClientViewModel>();
        builder.Services.AddTransient<MyOrdersViewModel>();
        builder.Services.AddTransient<OrderDetailClientViewModel>();
        builder.Services.AddTransient<ServiceRequestViewModel>();
        builder.Services.AddTransient<ConfirmationViewModel>();
        builder.Services.AddTransient<PaymentViewModel>();
        builder.Services.AddTransient<ReviewPopupViewModel>();
        builder.Services.AddTransient<ChatViewModel>();
        builder.Services.AddTransient<ProfileClientViewModel>();
        builder.Services.AddTransient<HomeProviderViewModel>();
        builder.Services.AddTransient<MyOrdersProviderViewModel>();
        builder.Services.AddTransient<OrderDetailProviderViewModel>();
        builder.Services.AddTransient<AddServiceViewModel>();
        builder.Services.AddTransient<ProfileProviderViewModel>();
        builder.Services.AddTransient<ReviewReceivedPopupViewModel>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterSelectorPage>();
        builder.Services.AddTransient<RegisterClientPage>();
        builder.Services.AddTransient<RegisterProviderPage>();
        builder.Services.AddTransient<AdminConfigsPage>();
        builder.Services.AddTransient<AdminConfigEditPage>();
        builder.Services.AddTransient<OfflinePage>();
        builder.Services.AddTransient<CategoriesPage>();
        builder.Services.AddTransient<ServicesByCategoryPage>();
        builder.Services.AddTransient<ProviderCatalogPage>();
        builder.Services.AddTransient<ServiceSearchPage>();
        builder.Services.AddTransient<SearchPage>();
        builder.Services.AddTransient<ProviderDetailPage>();
        builder.Services.AddTransient<HomeClientPage>();
        builder.Services.AddTransient<MyOrdersPage>();
        builder.Services.AddTransient<OrderDetailClientPage>();
        builder.Services.AddTransient<ServiceRequestPage>();
        builder.Services.AddTransient<ConfirmationPage>();
        builder.Services.AddTransient<PaymentPage>();
        builder.Services.AddTransient<ReviewPopupPage>();
        builder.Services.AddTransient<ChatPage>();
        builder.Services.AddTransient<ProfileClientPage>();
        builder.Services.AddTransient<HomeProviderPage>();
        builder.Services.AddTransient<MyOrdersProviderPage>();
        builder.Services.AddTransient<OrderDetailProviderPage>();
        builder.Services.AddTransient<AddServicePage>();
        builder.Services.AddTransient<ProfileProviderPage>();
        builder.Services.AddTransient<ReviewReceivedPopupPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
