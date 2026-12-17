using ExpedienT.Mobile.Configuration;
using ExpedienT.Mobile.Services.Autenticacion;
using ExpedienT.Mobile.Services.Dashboard;
using ExpedienT.Mobile.Services.Expedientes;
using ExpedienT.Mobile.ViewModels.Autenticacion;
using ExpedienT.Mobile.ViewModels.Dashboard;
using ExpedienT.Mobile.ViewModels.Expedientes;
using ExpedienT.Mobile.Views.Autenticacion;
using ExpedienT.Mobile.Views.Dashboard;
using ExpedienT.Mobile.Views.Expedientes;
using ExpedienT.Mobile.Services;
using Microsoft.Extensions.Logging;
using ExpedienT.Mobile.Services.Categorias;
using ExpedienT.Mobile.Services.Documentos;
using ExpedienT.Mobile.ViewModels.Documentos;
using ExpedienT.Mobile.Views.Documentos;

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
        builder.Services.AddSingleton<DispositivoService>();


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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
