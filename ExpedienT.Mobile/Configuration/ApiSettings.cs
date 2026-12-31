
namespace ExpedienT.Mobile.Configuration;

public static class ApiSettings
{
#if ANDROID

    // true: emulador Android.
    // false: teléfono Android físico.
    private const bool UsarEmuladorAndroid = true;

    private const string UrlEmulador =
        "http://10.0.2.2:5263/";

    private const string UrlDispositivoFisico =
        "http://192.168.1.100:5263/";

    public const string BaseUrl =
        UsarEmuladorAndroid
            ? UrlEmulador
            : UrlDispositivoFisico;

#else

    public const string BaseUrl =
        "http://localhost:5263/";

#endif
}
