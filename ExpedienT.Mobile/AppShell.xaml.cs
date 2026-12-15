
using ExpedienT.Mobile.Views.Autenticacion;
using ExpedienT.Mobile.Views.Dashboard;

namespace ExpedienT.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(LoginPage),
            typeof(LoginPage));

        Routing.RegisterRoute(
            nameof(DashboardPage),
            typeof(DashboardPage));
    }
}
