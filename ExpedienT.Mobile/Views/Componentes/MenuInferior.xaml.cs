using ExpedienT.Mobile.Views.Dashboard;
using ExpedienT.Mobile.Views.Expedientes;
using ExpedienT.Mobile.Views.Notificaciones;
using ExpedienT.Mobile.Views.Perfil;

namespace ExpedienT.Mobile.Views.Componentes;

public partial class MenuInferior : ContentView
{
    private bool _navegando;

    public MenuInferior()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty PaginaActivaProperty =
        BindableProperty.Create(
            nameof(PaginaActiva),
            typeof(string),
            typeof(MenuInferior),
            string.Empty,
            propertyChanged: OnPaginaActivaChanged);

    public string PaginaActiva
    {
        get => (string)GetValue(PaginaActivaProperty);
        set => SetValue(PaginaActivaProperty, value);
    }

    private static void OnPaginaActivaChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is MenuInferior menu)
            menu.ActualizarSeleccion();
    }

    // Actualizar colores del menú inferior
    private void ActualizarSeleccion()
    {
        var azul =
            (Color)Application.Current!.Resources["Azul"];

        var secundario =
            (Color)Application.Current.Resources["TextoSecundario"];

        bool inicioActivo =
            PaginaActiva == "Inicio";

        bool expedientesActivo =
            PaginaActiva == "Expedientes";

        bool documentosActivo =
            PaginaActiva == "Documentos";

        bool avisosActivo =
            PaginaActiva == "Avisos";

        bool perfilActivo =
            PaginaActiva == "Perfil";

        // Inicio
        IconoInicio.Stroke =
            inicioActivo ? azul : secundario;

        TextoInicio.TextColor =
            inicioActivo ? azul : secundario;

        // Expedientes
        IconoExpedientes.Stroke =
            expedientesActivo ? azul : secundario;

        TextoExpedientes.TextColor =
            expedientesActivo ? azul : secundario;

        // Documentos
        IconoDocumentos.Stroke =
            documentosActivo ? azul : secundario;

        TextoDocumentos.TextColor =
            documentosActivo ? azul : secundario;

        // Avisos
        IconoAvisos.Stroke =
            avisosActivo ? azul : secundario;

        TextoAvisos.TextColor =
            avisosActivo ? azul : secundario;

        // Perfil
        IconoPerfil.Stroke =
            perfilActivo ? azul : secundario;

        TextoPerfil.TextColor =
            perfilActivo ? azul : secundario;
    }

    // Navegar al inicio
    private async void OnInicioClicked(
        object sender,
        TappedEventArgs e)
    {
        if (_navegando || PaginaActiva == "Inicio")
            return;

        try
        {
            _navegando = true;

            await Shell.Current.GoToAsync("//inicio");
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error",
                "No fue posible acceder al inicio.",
                "Aceptar");
        }
        finally
        {
            _navegando = false;
        }
    }

    // Navegar al módulo de expedientes
    private async void OnExpedientesClicked(
        object sender,
        TappedEventArgs e)
    {
        if (_navegando)
            return;

        try
        {
            _navegando = true;

            if (Shell.Current.CurrentPage
                is ExpedientesPage paginaActual)
            {
                paginaActual.ActivarModoExpedientes();
                return;
            }

            await Shell.Current.GoToAsync(
                "//expedientes",
                new ShellNavigationQueryParameters
                {
                    { "ModoCarga", false },
                    { "ModoDocumentos", false }
                });
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error",
                "No fue posible acceder a los expedientes.",
                "Aceptar");
        }
        finally
        {
            _navegando = false;
        }
    }

    // Navegar al módulo de documentos
    private async void OnDocumentosClicked(
        object sender,
        TappedEventArgs e)
    {
        if (_navegando || PaginaActiva == "Documentos")
            return;

        try
        {
            _navegando = true;

            if (Shell.Current.CurrentPage
                is ExpedientesPage paginaActual)
            {
                paginaActual.ActivarModoDocumentos();
            }
            else
            {
                await Shell.Current.GoToAsync(
                    "//expedientes",
                    new ShellNavigationQueryParameters
                    {
                        { "ModoCarga", false },
                        { "ModoDocumentos", true }
                    });
            }

            await Shell.Current.DisplayAlertAsync(
                "Consultar documentos",
                "Seleccione un expediente para visualizar sus documentos.",
                "Aceptar");
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error",
                "No fue posible acceder al módulo de documentos.",
                "Aceptar");
        }
        finally
        {
            _navegando = false;
        }
    }

    // Navegar al módulo de avisos
    private async void OnAvisosClicked(
        object sender,
        TappedEventArgs e)
    {
        if (_navegando || PaginaActiva == "Avisos")
            return;

        try
        {
            _navegando = true;

            await Shell.Current.GoToAsync(
                nameof(AvisosPage));
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error",
                "No fue posible acceder a las notificaciones.",
                "Aceptar");
        }
        finally
        {
            _navegando = false;
        }
    }

    // Navegar al perfil del usuario
    private async void OnPerfilClicked(
        object sender,
        TappedEventArgs e)
    {
        if (_navegando || PaginaActiva == "Perfil")
            return;

        try
        {
            _navegando = true;

            await Shell.Current.GoToAsync(
                nameof(PerfilPage));
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error",
                "No fue posible acceder al perfil del usuario.",
                "Aceptar");
        }
        finally
        {
            _navegando = false;
        }
    }
}