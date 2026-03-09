using Microsoft.Extensions.DependencyInjection;
using Syncfusion.Licensing;

namespace ContactsApp;

public partial class App : Application
{
    public App()
    {
        SyncfusionLicenseProvider.RegisterLicense("33322e302e303b33323boV+KSX/rUSUUOgN6ia2EPOr/RRQ8jMFdo4s/ztOC7KU=");
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}