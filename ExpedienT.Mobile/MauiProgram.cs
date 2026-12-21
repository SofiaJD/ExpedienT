using ExpedienT.Mobile.Configuration;
using ExpedienT.Mobile.Services.Autenticacion;
using ExpedienT.Mobile.Services.Categorias;
using ExpedienT.Mobile.Services.Dashboard;
using ExpedienT.Mobile.Services.Documentos;
using ExpedienT.Mobile.Services.Expedientes;
using ExpedienT.Mobile.Services.Instituciones;
using ExpedienT.Mobile.Services.Notificaciones;
using ExpedienT.Mobile.Services.Usuarios;
using ExpedienT.Mobile.ViewModels.Autenticacion;
using ExpedienT.Mobile.ViewModels.Dashboard;
using ExpedienT.Mobile.ViewModels.Expedientes;
using ExpedienT.Mobile.ViewModels.Documentos;
using ExpedienT.Mobile.Views.Autenticacion;
using ExpedienT.Mobile.Views.Categorias;
using ExpedienT.Mobile.Views.Dashboard;
using ExpedienT.Mobile.Views.Documentos;
using ExpedienT.Mobile.Views.Expedientes;
using ExpedienT.Mobile.Views.Notificaciones;
using ExpedienT.Mobile.Views.Perfil;
using ExpedienT.Mobile.Views.Usuarios;
using Microsoft.Extensions.Logging;

namespace ExpedienT.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont(
                    "OpenSans-Regular.ttf",
                    "AppFontRegular");

                fonts.AddFont(
                    "OpenSans-Semibold.ttf",
                    "AppFontSemibold");
            });

        // Comunicación con ExpedienT.Api
        builder.Services.AddSingleton(sp =>
        {
            return new HttpClient
            {
                BaseAddress = new Uri(ApiSettings.BaseUrl)
            };
        });

        // Servicios
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<DashboardService>();
        builder.Services.AddSingleton<ExpedienteService>();
        builder.Services.AddSingleton<CategoriaService>();
        builder.Services.AddSingleton<DocumentoService>();
        builder.Services.AddSingleton<InstitucionService>();
        builder.Services.AddSingleton<UsuarioService>();
        builder.Services.AddSingleton<NotificacionService>();

        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<ExpedienteViewModel>();
        builder.Services.AddTransient<CrearExpedienteViewModel>();
        builder.Services.AddTransient<DetalleExpedienteViewModel>();
        builder.Services.AddTransient<EditarExpedienteViewModel>();
        builder.Services.AddTransient<DocumentosViewModel>();

        // Vistas
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<ExpedientesPage>();
        builder.Services.AddTransient<CrearExpedientePage>();
        builder.Services.AddTransient<DetalleExpedientePage>();
        builder.Services.AddTransient<EditarExpedientePage>();
        builder.Services.AddTransient<DocumentosPage>();
        builder.Services.AddTransient<CategoriasPage>();
        builder.Services.AddTransient<UsuariosPage>();
        builder.Services.AddTransient<AvisosPage>();
        builder.Services.AddTransient<PerfilPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}