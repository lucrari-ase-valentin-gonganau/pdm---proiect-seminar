namespace PontajApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        // Register routes for navigation with back button support
        Routing.RegisterRoute(nameof(Views.DashboardPage), typeof(Views.DashboardPage));
        Routing.RegisterRoute(nameof(Views.PontajPage), typeof(Views.PontajPage));
        Routing.RegisterRoute(nameof(Views.IstoricPage), typeof(Views.IstoricPage));
        Routing.RegisterRoute(nameof(Views.AngajatiPage), typeof(Views.AngajatiPage));
        Routing.RegisterRoute(nameof(Views.RaportPage), typeof(Views.RaportPage));
        Routing.RegisterRoute(nameof(Views.SarbatoriPage), typeof(Views.SarbatoriPage));
        Routing.RegisterRoute(nameof(Views.SetariPage), typeof(Views.SetariPage));
    }
}