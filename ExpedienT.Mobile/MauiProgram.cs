
using ExpedienT.Mobile.Configuration;
using ExpedienT.Mobile.Services.Autenticacion;
using ExpedienT.Mobile.Services.Dashboard;
using ExpedienT.Mobile.ViewModels.Autenticacion;
using ExpedienT.Mobile.ViewModels.Dashboard;
using ExpedienT.Mobile.Views.Autenticacion;
using ExpedienT.Mobile.Views.Dashboard;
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

        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();

        // Vistas
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DashboardPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
