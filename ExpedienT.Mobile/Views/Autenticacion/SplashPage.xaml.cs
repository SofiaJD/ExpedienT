using ExpedienT.Mobile.Services.Autenticacion;
using Microsoft.Extensions.DependencyInjection;

namespace ExpedienT.Mobile.Views.Autenticacion;

public partial class SplashPage : ContentPage
{
    private bool _verificandoSesion = true;
    private bool _navegando;

    public SplashPage()
    {
        InitializeComponent();

        Loaded += OnPaginaCargada;
    }

    // Comprobar si existe una sesión guardada
    private async void OnPaginaCargada(
        object? sender,
        EventArgs e)
    {
        Loaded -= OnPaginaCargada;

        try
        {
            _verificandoSesion = true;

            var servicios = Handler?.MauiContext?.Services;

            if (servicios is null)
                return;

            var authService =
                servicios.GetRequiredService<AuthService>();

            // Recuperar la sesión almacenada
            bool sesionRestaurada =
                await authService.RestaurarSesionAsync();

            // Acceder directamente al Dashboard
            // si la sesión no ha expirado.
            if (sesionRestaurada &&
                authService.SesionActual is not null &&
                Shell.Current.CurrentPage == this)
            {
                _navegando = true;

                await Shell.Current.GoToAsync("//inicio");
            }
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Inicio de sesión",
                "No fue posible recuperar la sesión. " +
                "Inicie sesión nuevamente.",
                "Aceptar");
        }
        finally
        {
            _verificandoSesion = false;
            _navegando = false;
        }
    }

    // Acceder manualmente al inicio de sesión
    private async void OnComenzarClicked(
        object sender,
        EventArgs e)
    {
        if (_verificandoSesion || _navegando)
            return;

        try
        {
            _navegando = true;

            await Shell.Current.GoToAsync(
                nameof(LoginPage));
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Error",
                "No fue posible acceder al inicio de sesión.",
                "Aceptar");
        }
        finally
        {
            _navegando = false;
        }
    }
}