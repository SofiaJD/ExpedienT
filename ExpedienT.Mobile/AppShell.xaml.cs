using ExpedienT.Mobile.Views.Autenticacion;
using ExpedienT.Mobile.Views.Dashboard;
using ExpedienT.Mobile.Views.Documentos;
using ExpedienT.Mobile.Views.Expedientes;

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
            nameof(CrearExpedientePage),
            typeof(CrearExpedientePage));

        Routing.RegisterRoute(
            nameof(DetalleExpedientePage),
            typeof(DetalleExpedientePage));

        Routing.RegisterRoute(
            nameof(EditarExpedientePage),
            typeof(EditarExpedientePage));

        Routing.RegisterRoute(
            nameof(DocumentosPage),
            typeof(DocumentosPage));
    }
}
