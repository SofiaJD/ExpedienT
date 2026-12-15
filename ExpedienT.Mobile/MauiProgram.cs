using ExpedienT.Mobile.Configuration;
using ExpedienT.Mobile.Services.Autenticacion;
using ExpedienT.Mobile.ViewModels.Autenticacion;
using ExpedienT.Mobile.Views.Autenticacion;
using Microsoft.Extensions.Logging;
using ExpedienT.Mobile.Models.Autenticacion;
using System.Net.Http.Json;
using System.Text.Json;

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

        // Autenticación
        builder.Services.AddSingleton<AuthService>();

        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();

        // Vistas
        builder.Services.AddTransient<LoginPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}