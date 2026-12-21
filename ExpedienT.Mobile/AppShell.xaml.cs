using ExpedienT.Mobile.Views.Autenticacion;
using ExpedienT.Mobile.Views.Categorias;
using ExpedienT.Mobile.Views.Dashboard;
using ExpedienT.Mobile.Views.Documentos;
using ExpedienT.Mobile.Views.Expedientes;
using ExpedienT.Mobile.Views.Notificaciones;
using ExpedienT.Mobile.Views.Perfil;
using ExpedienT.Mobile.Views.Usuarios;

namespace ExpedienT.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Inicio de sesión
        Routing.RegisterRoute(
            nameof(LoginPage),
            typeof(LoginPage));

        // Crear expediente
        Routing.RegisterRoute(
            nameof(CrearExpedientePage),
            typeof(CrearExpedientePage));

        // Detalle de expediente
        Routing.RegisterRoute(
            nameof(DetalleExpedientePage),
            typeof(DetalleExpedientePage));

        // Editar expediente
        Routing.RegisterRoute(
            nameof(EditarExpedientePage),
            typeof(EditarExpedientePage));

        // Gestión de documentos
        Routing.RegisterRoute(
            nameof(DocumentosPage),
            typeof(DocumentosPage));

        // Gestión de categorías
        Routing.RegisterRoute(
            nameof(CategoriasPage),
            typeof(CategoriasPage));

        // Gestión de usuarios
        Routing.RegisterRoute(
            nameof(UsuariosPage),
            typeof(UsuariosPage));

        // Gestión de avisos y notificaciones
        Routing.RegisterRoute(
            nameof(AvisosPage),
            typeof(AvisosPage));

        // Perfil del usuario autenticado
        Routing.RegisterRoute(
            nameof(PerfilPage),
            typeof(PerfilPage));
    }
}