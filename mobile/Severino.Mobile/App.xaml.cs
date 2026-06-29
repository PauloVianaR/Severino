using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.ApplicationModel;

namespace Severino.Mobile;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var services = IPlatformApplication.Current!.Services;
        var tokenStorage = services.GetRequiredService<Severino.Mobile.Services.ITokenStorageService>();

        var window = new Window(new AppShell(tokenStorage));
        window.Width = 414;
        window.Height = 896;
        window.MaximumWidth = 414;
        window.MaximumHeight = 896;
        window.MinimumWidth = 320;
        window.MinimumHeight = 568;
        return window;
    }
}
