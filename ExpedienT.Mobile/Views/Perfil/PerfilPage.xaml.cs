using ExpedienT.Mobile.Models.Usuarios;
using ExpedienT.Mobile.Services.Autenticacion;
using ExpedienT.Mobile.Services.Instituciones;
using ExpedienT.Mobile.Services.Usuarios;
using ExpedienT.Mobile.Views.Autenticacion;
using Microsoft.Maui.Graphics;
using System.Globalization;
using System.Linq;
using System.Net.Http;

namespace ExpedienT.Mobile.Views.Perfil;

public partial class PerfilPage : ContentPage
{
    private readonly AuthService _authService;

    private readonly UsuarioService _usuarioService;

    private readonly InstitucionService _institucionService;

    private bool _cargando;
    private bool _cerrandoSesion;

    public PerfilPage(
        AuthService authService,
        UsuarioService usuarioService,
        InstitucionService institucionService)
    {
        InitializeComponent();

        _authService = authService;
        _usuarioService = usuarioService;
        _institucionService = institucionService;
    }

    // Cargar información del usuario autenticado
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarPerfilAsync();
    }

    // Adaptar el contenido al tamaño de la ventana
    private void OnContenedorSizeChanged(
        object sender,
        EventArgs e)
    {
        if (sender is not VerticalStackLayout contenedor ||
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

    // Consultar información del perfil
    private async Task CargarPerfilAsync()
    {
        if (_cargando || _cerrandoSesion)
            return;

        var sesion = _authService.SesionActual;

        if (sesion is null)
        {
            MostrarError(
                "No existe una sesión activa.");

            return;
        }

        try
        {
            _cargando = true;

            IndicadorCarga.IsVisible = true;
            IndicadorCarga.IsRunning = true;

            BtnActualizar.IsEnabled = false;

            LblError.IsVisible = false;

            // Mostrar información de la sesión
            LblNombrePrincipal.Text = sesion.Nombre;
            LblNombre.Text = sesion.Nombre;
            LblCorreo.Text = sesion.Correo;

            LblIniciales.Text =
                ObtenerIniciales(sesion.Nombre);

            string rolInicial =
                ObtenerNombreRol(sesion.IdRol);

            LblRol.Text = rolInicial;
            LblRolPrincipal.Text = rolInicial;

            LblInstitucion.Text = "—";
            LblFechaRegistro.Text = "—";
            LblEstado.Text = "—";

            BorderEstado.BackgroundColor =
                Color.FromArgb("#E0EFFF");

            LblEstado.TextColor =
                Color.FromArgb("#15395F");

            // Consultar datos actualizados del usuario
            var tareaUsuario =
                _usuarioService.ObtenerUsuarioPorIdAsync(
                    sesion.IdUsuario);

            var tareaInstituciones =
                _institucionService.ObtenerInstitucionesAsync();

            await Task.WhenAll(
                tareaUsuario,
                tareaInstituciones);

            var usuario = await tareaUsuario;

            var instituciones =
                await tareaInstituciones;

            // Evitar actualizar una sesión que ya fue cerrada
            if (_cerrandoSesion ||
                !ReferenceEquals(
                    sesion,
                    _authService.SesionActual))
                return;

            // Información personal
            LblNombrePrincipal.Text = usuario.Nombre;
            LblNombre.Text = usuario.Nombre;
            LblCorreo.Text = usuario.Correo;

            LblIniciales.Text =
                ObtenerIniciales(usuario.Nombre);

            // Consultar nombre del rol
            string nombreRol =
                ObtenerNombreRol(usuario.IdRol);

            LblRol.Text = nombreRol;
            LblRolPrincipal.Text = nombreRol;

            // Consultar institución
            var institucion =
                instituciones.FirstOrDefault(
                    i => i.IdInstitucion ==
                         usuario.IdInstitucion);

            LblInstitucion.Text =
                institucion?.Nombre ??
                "Institución no disponible";

            // Fecha de registro
            LblFechaRegistro.Text =
                usuario.FechaCreacion != default
                    ? usuario.FechaCreacion.ToString(
                        "dd/MM/yyyy",
                        CultureInfo.GetCultureInfo("es-DO"))
                    : "No disponible";

            // Estado de la cuenta
            if (usuario.Estado)
            {
                LblEstado.Text = "Activo";

                LblEstado.TextColor =
                    Color.FromArgb("#15803D");

                BorderEstado.BackgroundColor =
                    Color.FromArgb("#DCFCE7");
            }
            else
            {
                LblEstado.Text = "Inactivo";

                LblEstado.TextColor =
                    Color.FromArgb("#B91C1C");

                BorderEstado.BackgroundColor =
                    Color.FromArgb("#FEE2E2");
            }
        }
        catch (UnauthorizedAccessException)
        {
            MostrarError(
                "La sesión ha expirado. Inicia sesión nuevamente.");
        }
        catch (HttpRequestException)
        {
            MostrarError(
                "No fue posible consultar todos los datos del perfil.");
        }
        catch (OperationCanceledException)
        {
            MostrarError(
                "La consulta superó el tiempo de espera.");
        }
        catch (Exception)
        {
            MostrarError(
                "Ocurrió un error al cargar el perfil.");
        }
        finally
        {
            _cargando = false;

            IndicadorCarga.IsRunning = false;
            IndicadorCarga.IsVisible = false;

            BtnActualizar.IsEnabled = true;
        }
    }

    // Obtener el nombre del rol
    private static string ObtenerNombreRol(int idRol)
    {
        var roles = RolDto.ObtenerRoles();

        var rol = roles.FirstOrDefault(
            r => r.IdRol == idRol);

        return rol?.NombreRol ?? "Rol no disponible";
    }

    // Generar iniciales automáticamente
    private static string ObtenerIniciales(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return "U";

        var palabras = nombre.Trim().Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries);

        if (palabras.Length == 1)
        {
            return palabras[0]
                .Substring(0, 1)
                .ToUpperInvariant();
        }

        return (
            palabras[0].Substring(0, 1) +
            palabras[1].Substring(0, 1)
        ).ToUpperInvariant();
    }

    // Actualizar perfil manualmente
    private async void OnActualizarClicked(
        object sender,
        EventArgs e)
    {
        await CargarPerfilAsync();
    }

    // Mostrar mensajes de error
    private void MostrarError(string mensaje)
    {
        LblError.Text = mensaje;
        LblError.IsVisible = true;
    }

    // Regresar a la pantalla anterior
    private async void OnVolverClicked(
        object sender,
        EventArgs e)
    {
        if (_cerrandoSesion)
            return;

        await Shell.Current.GoToAsync("..");
    }

    // Confirmar y cerrar la sesión
    private async void OnCerrarSesionClicked(
        object sender,
        EventArgs e)
    {
        if (_cerrandoSesion)
            return;

        bool confirmar = await DisplayAlertAsync(
            "Cerrar sesión",
            "¿Está seguro de que desea cerrar la sesión?",
            "Sí, cerrar sesión",
            "Cancelar");

        if (!confirmar)
            return;

        var ventana = Window;

        if (ventana is null)
        {
            MostrarError(
                "No fue posible identificar la ventana actual.");

            return;
        }

        try
        {
            _cerrandoSesion = true;

            BtnCerrarSesion.IsEnabled = false;

            // Crear una nueva navegación
            var nuevoShell = new AppShell();

            nuevoShell.Loaded += OnNuevoShellLoaded;

            // Eliminar la sesión almacenada en memoria
            _authService.CerrarSesion();

            // Reemplazar la navegación anterior
            ventana.Page = nuevoShell;
        }
        catch (Exception)
        {
            _cerrandoSesion = false;

            BtnCerrarSesion.IsEnabled = true;

            await DisplayAlertAsync(
                "Error",
                "No fue posible completar el cierre de sesión.",
                "Aceptar");
        }
    }

    // Abrir el inicio de sesión
    private async void OnNuevoShellLoaded(
        object? sender,
        EventArgs e)
    {
        if (sender is not AppShell shell)
            return;

        shell.Loaded -= OnNuevoShellLoaded;

        try
        {
            if (shell.CurrentPage is not LoginPage)
            {
                await shell.GoToAsync(
                    nameof(LoginPage));
            }
        }
        catch (Exception)
        {
            await shell.DisplayAlertAsync(
                "Sesión cerrada",
                "Continúe desde la pantalla de bienvenida.",
                "Aceptar");
        }
    }
}