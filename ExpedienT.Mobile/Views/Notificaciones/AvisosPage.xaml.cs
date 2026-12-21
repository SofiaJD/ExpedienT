using ExpedienT.Mobile.Models.Notificaciones;
using ExpedienT.Mobile.Services.Notificaciones;
using System.Linq;
using System.Net;
using System.Net.Http;

namespace ExpedienT.Mobile.Views.Notificaciones;

public partial class AvisosPage : ContentPage
{
    private readonly NotificacionService _notificacionService;

    private bool _ocupado;

    public AvisosPage(
        NotificacionService notificacionService)
    {
        InitializeComponent();

        _notificacionService = notificacionService;
    }

    // Cargar notificaciones al abrir la pantalla
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarNotificacionesAsync();
    }

    // Adaptar el contenido al tamaño de la ventana
    private void OnContenedorSizeChanged(
        object sender,
        EventArgs e)
    {
        if (sender is not Grid contenedor ||
            contenedor.Width <= 0)
            return;

        const double anchoMaximo = 850;

        double margenHorizontal = Math.Max(
            16,
            (contenedor.Width - anchoMaximo) / 2);

        contenedor.Padding = new Thickness(
            margenHorizontal,
            18,
            margenHorizontal,
            18);
    }

    // Controlar el estado de carga
    private void CambiarEstadoCarga(bool ocupado)
    {
        _ocupado = ocupado;

        IndicadorCarga.IsVisible = ocupado;
        IndicadorCarga.IsRunning = ocupado;

        BtnActualizar.IsEnabled = !ocupado;
        BtnVolver.IsEnabled = !ocupado;
        ListaAvisos.IsEnabled = !ocupado;
    }

    // Consultar notificaciones desde la API
    private async Task CargarNotificacionesAsync()
    {
        if (_ocupado)
            return;

        try
        {
            CambiarEstadoCarga(true);

            LblError.IsVisible = false;

            ListaAvisos.IsVisible = false;

            LblTotalPendientes.Text = "—";

            LblResumenAvisos.Text =
                "Consultando notificaciones...";

            await ActualizarListadoAsync();
        }
        catch (Exception ex)
        {
            MostrarError(
                ObtenerMensajeError(ex));
        }
        finally
        {
            CambiarEstadoCarga(false);
        }
    }

    // Organizar y mostrar las notificaciones
    private async Task ActualizarListadoAsync()
    {
        var notificaciones =
            await _notificacionService
                .ObtenerNotificacionesAsync();

        // Ordenar desde la más reciente
        var avisosOrdenados = notificaciones
            .OrderByDescending(aviso => aviso.Fecha)
            .ThenByDescending(
                aviso => aviso.IdNotificacion)
            .ToList();

        // Calcular estadísticas
        int total = avisosOrdenados.Count;

        int pendientes = avisosOrdenados.Count(
            aviso => aviso.EsPendiente);

        int leidos = avisosOrdenados.Count(
            aviso => aviso.EsLeida);

        // Actualizar información del resumen
        LblTotalPendientes.Text =
            pendientes.ToString();

        LblResumenAvisos.Text =
            $"{total} en total · {leidos} leídos";

        // Mostrar el listado actualizado
        ListaAvisos.ItemsSource = avisosOrdenados;

        ListaAvisos.IsVisible = true;

        LblError.IsVisible = false;
    }

    // Marcar notificación como leída
    private async void OnMarcarLeidoClicked(
        object sender,
        EventArgs e)
    {
        if (_ocupado)
            return;

        if (sender is not Button boton ||
            boton.CommandParameter is not NotificacionDto aviso)
            return;

        if (!aviso.EsPendiente)
            return;

        bool actualizado = false;

        try
        {
            CambiarEstadoCarga(true);

            await _notificacionService
                .MarcarComoLeidaAsync(
                    aviso.IdNotificacion);

            actualizado = true;

            // Actualizar listado y contador
            await ActualizarListadoAsync();
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.NotFound
                  && !actualizado)
        {
            MostrarError(
                "El aviso ya fue leído o no está disponible. " +
                "Presiona Actualizar.");
        }
        catch (Exception ex)
        {
            if (actualizado)
            {
                MostrarError(
                    "El aviso fue marcado como leído, " +
                    "pero no se pudo actualizar el listado. " +
                    "Presiona Actualizar.");
            }
            else
            {
                await DisplayAlertAsync(
                    "No se pudo actualizar el aviso",
                    ObtenerMensajeError(ex),
                    "Aceptar");
            }
        }
        finally
        {
            CambiarEstadoCarga(false);
        }
    }

    // Actualizar manualmente
    private async void OnActualizarClicked(
        object sender,
        EventArgs e)
    {
        await CargarNotificacionesAsync();
    }

    // Regresar a la pantalla anterior
    private async void OnVolverClicked(
        object sender,
        EventArgs e)
    {
        if (_ocupado)
            return;

        await Shell.Current.GoToAsync("..");
    }

    // Mostrar errores de consulta
    private void MostrarError(string mensaje)
    {
        LblError.Text = mensaje;
        LblError.IsVisible = true;

        ListaAvisos.IsVisible = false;

        LblTotalPendientes.Text = "—";

        LblResumenAvisos.Text =
            "Información no disponible.";
    }

    // Manejo de errores
    private static string ObtenerMensajeError(
        Exception ex)
    {
        return ex switch
        {
            UnauthorizedAccessException =>
                "La sesión no es válida. Inicia sesión nuevamente.",

            ArgumentException =>
                ex.Message,

            OperationCanceledException =>
                "La solicitud superó el tiempo de espera.",

            HttpRequestException httpEx
                when httpEx.StatusCode.HasValue =>
                httpEx.Message,

            HttpRequestException =>
                "No fue posible conectar con el servidor.",

            _ =>
                "Ocurrió un error al procesar las notificaciones."
        };
    }
}