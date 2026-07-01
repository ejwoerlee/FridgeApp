using FridgeApp.Data;

namespace FridgeApp;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = default!;

    public App(IServiceProvider services, IDatabaseInitializer initializer)
    {
        Services = services;
        InitializeComponent();

        _ = initializer.InitializeAsync();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
