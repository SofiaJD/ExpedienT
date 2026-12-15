
using ExpedienT.Mobile.Views.Autenticacion;

namespace ExpedienT.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(LoginPage),
            typeof(LoginPage));
    }
}

