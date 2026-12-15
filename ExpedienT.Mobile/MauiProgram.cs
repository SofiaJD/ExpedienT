using ExpedienT.Mobile.Configuration;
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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
