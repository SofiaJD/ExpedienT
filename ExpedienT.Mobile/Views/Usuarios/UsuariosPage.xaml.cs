using ExpedienT.Mobile.Models.Instituciones;
using ExpedienT.Mobile.Models.Usuarios;
using ExpedienT.Mobile.Services.Instituciones;
using ExpedienT.Mobile.Services.Usuarios;
using Microsoft.Maui.Graphics;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Net.Http;

namespace ExpedienT.Mobile.Views.Usuarios;

public partial class UsuariosPage : ContentPage
{
    private readonly UsuarioService _usuarioService;
    private readonly InstitucionService _institucionService;

    private readonly List<RolDto> _roles =
        RolDto.ObtenerRoles();

    private List<InstitucionDto> _instituciones =
        new List<InstitucionDto>();

    private bool _ocupado;
    private int _idUsuarioEdicion;

    public UsuariosPage(
        UsuarioService usuarioService,
        InstitucionService institucionService)
    {
        InitializeComponent();

        _usuarioService = usuarioService;
        _institucionService = institucionService;

        PickerRol.ItemsSource = _roles;

        BtnNuevoUsuario.IsEnabled = false;
    }

    // Cargar información al abrir la pantalla
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!PanelFormulario.IsVisible)
        {
            await CargarUsuariosAsync();
        }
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

        PanelListado.IsEnabled = !ocupado;
        PanelFormulario.IsEnabled = !ocupado;
    }

    // Obtener usuarios e instituciones
    private async Task CargarUsuariosAsync()
    {
        if (_ocupado)
            return;

        try
        {
            CambiarEstadoCarga(true);

            LblError.IsVisible = false;
            ListaUsuarios.IsVisible = false;
            BtnNuevoUsuario.IsEnabled = false;

            LblTotalUsuarios.Text = "—";
            LblResumenUsuarios.Text =
                "Consultando información...";

            // Consultar ambos servicios simultáneamente
            var tareaUsuarios =
                _usuarioService.ObtenerUsuariosAsync();

            var tareaInstituciones =
                _institucionService.ObtenerInstitucionesAsync();

            await Task.WhenAll(
                tareaUsuarios,
                tareaInstituciones);

            var usuarios = await tareaUsuarios;

            _instituciones = await tareaInstituciones;

            // Preparar los nombres de roles
            var nombresRoles = _roles.ToDictionary(
                rol => rol.IdRol,
                rol => rol.NombreRol);

            // Preparar los nombres de instituciones
            var nombresInstituciones =
                _instituciones.ToDictionary(
                    institucion => institucion.IdInstitucion,
                    institucion => institucion.Nombre);

            var comparador = StringComparer.Create(
                CultureInfo.GetCultureInfo("es-DO"),
                true);

            // Orden alfabético y numeración consecutiva
            var usuariosOrdenados = usuarios
                .OrderBy(
                    usuario => usuario.Nombre,
                    comparador)
                .ThenBy(usuario => usuario.IdUsuario)
                .Select((usuario, indice) =>
                    new UsuarioFila
                    {
                        Numero = indice + 1,

                        IdUsuario = usuario.IdUsuario,

                        Nombre = usuario.Nombre,

                        Correo = usuario.Correo,

                        NombreRol =
                            nombresRoles.TryGetValue(
                                usuario.IdRol,
                                out var nombreRol)
                            ? nombreRol
                            : $"Rol {usuario.IdRol}",

                        NombreInstitucion =
                            nombresInstituciones.TryGetValue(
                                usuario.IdInstitucion,
                                out var nombreInstitucion)
                            ? nombreInstitucion
                            : $"Institución {usuario.IdInstitucion}",

                        Estado = usuario.Estado,

                        FechaCreacion = usuario.FechaCreacion
                    })
                .ToList();

            ListaUsuarios.ItemsSource = usuariosOrdenados;

            int total = usuariosOrdenados.Count;

            int activos = usuariosOrdenados.Count(
                usuario => usuario.Estado);

            int inactivos = total - activos;

            LblTotalUsuarios.Text = total.ToString();

            LblResumenUsuarios.Text =
                $"{activos} activos · {inactivos} inactivos";

            ListaUsuarios.IsVisible = true;

            BtnNuevoUsuario.IsEnabled =
                _instituciones.Any(i => i.Estado);

            if (!BtnNuevoUsuario.IsEnabled)
            {
                LblError.Text =
                    "No hay instituciones activas disponibles para registrar usuarios.";

                LblError.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            LblError.Text = ObtenerMensajeError(ex);
            LblError.IsVisible = true;

            ListaUsuarios.IsVisible = false;

            LblTotalUsuarios.Text = "—";

            LblResumenUsuarios.Text =
                "Información no disponible.";
        }
        finally
        {
            CambiarEstadoCarga(false);
        }
    }

    // Abrir formulario de registro
    private void OnNuevoUsuarioClicked(
        object sender,
        EventArgs e)
    {
        if (_ocupado)
            return;

        _idUsuarioEdicion = 0;

        TxtNombre.Text = string.Empty;
        TxtCorreo.Text = string.Empty;
        TxtContrasena.Text = string.Empty;

        PickerRol.SelectedIndex = -1;

        PickerInstitucion.ItemsSource =
            _instituciones
                .Where(i => i.Estado)
                .ToList();

        PickerInstitucion.SelectedIndex = -1;

        SwitchEstado.IsToggled = true;

        PanelContrasena.IsVisible = true;
        PanelEstado.IsVisible = false;

        LblTituloFormulario.Text = "Nuevo usuario";

        BtnGuardar.Text = "Guardar";

        MostrarFormulario();
    }

    // Abrir formulario de edición
    private async void OnEditarUsuarioClicked(
        object sender,
        EventArgs e)
    {
        if (_ocupado)
            return;

        if (sender is not Button boton ||
            boton.CommandParameter is not UsuarioFila fila)
            return;

        try
        {
            CambiarEstadoCarga(true);

            var usuario =
                await _usuarioService
                    .ObtenerUsuarioPorIdAsync(
                        fila.IdUsuario);

            _idUsuarioEdicion = usuario.IdUsuario;

            TxtNombre.Text = usuario.Nombre;
            TxtCorreo.Text = usuario.Correo;

            TxtContrasena.Text = string.Empty;

            // Seleccionar el rol actual
            PickerRol.SelectedItem =
                _roles.FirstOrDefault(
                    rol => rol.IdRol == usuario.IdRol);

            // Mostrar instituciones disponibles
            var institucionesDisponibles =
                _instituciones
                    .Where(i =>
                        i.Estado ||
                        i.IdInstitucion == usuario.IdInstitucion)
                    .ToList();

            PickerInstitucion.ItemsSource =
                institucionesDisponibles;

            PickerInstitucion.SelectedItem =
                institucionesDisponibles.FirstOrDefault(
                    i => i.IdInstitucion ==
                         usuario.IdInstitucion);

            SwitchEstado.IsToggled = usuario.Estado;

            PanelContrasena.IsVisible = false;
            PanelEstado.IsVisible = true;

            LblTituloFormulario.Text = "Editar usuario";

            BtnGuardar.Text = "Actualizar";

            MostrarFormulario();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                ObtenerMensajeError(ex),
                "Aceptar");
        }
        finally
        {
            CambiarEstadoCarga(false);
        }
    }

    // Mostrar formulario
    private void MostrarFormulario()
    {
        PanelListado.IsVisible = false;
        PanelFormulario.IsVisible = true;

        BtnActualizar.IsVisible = false;

        LblErrorFormulario.IsVisible = false;
        LblErrorFormulario.Text = string.Empty;
    }

    // Cerrar formulario
    private void CerrarFormulario()
    {
        PanelFormulario.IsVisible = false;
        PanelListado.IsVisible = true;

        BtnActualizar.IsVisible = true;

        TxtNombre.Text = string.Empty;
        TxtCorreo.Text = string.Empty;
        TxtContrasena.Text = string.Empty;

        PickerRol.SelectedIndex = -1;
        PickerInstitucion.SelectedIndex = -1;

        LblErrorFormulario.IsVisible = false;

        _idUsuarioEdicion = 0;
    }

    // Guardar o actualizar usuario
    private async void OnGuardarClicked(
        object sender,
        EventArgs e)
    {
        if (_ocupado)
            return;

        string nombre =
            TxtNombre.Text?.Trim() ?? string.Empty;

        string correo =
            TxtCorreo.Text?.Trim() ?? string.Empty;

        string contrasena =
            TxtContrasena.Text ?? string.Empty;

        bool editando = _idUsuarioEdicion > 0;

        LblErrorFormulario.IsVisible = false;

        // Validar nombre
        if (string.IsNullOrWhiteSpace(nombre))
        {
            MostrarErrorFormulario(
                "El nombre del usuario es obligatorio.");

            TxtNombre.Focus();
            return;
        }

        // Validar correo
        if (string.IsNullOrWhiteSpace(correo))
        {
            MostrarErrorFormulario(
                "El correo electrónico es obligatorio.");

            TxtCorreo.Focus();
            return;
        }

        if (!new EmailAddressAttribute().IsValid(correo))
        {
            MostrarErrorFormulario(
                "Ingrese un correo electrónico válido.");

            TxtCorreo.Focus();
            return;
        }

        // Validar contraseña durante el registro
        if (!editando)
        {
            if (string.IsNullOrWhiteSpace(contrasena))
            {
                MostrarErrorFormulario(
                    "La contraseña es obligatoria.");

                TxtContrasena.Focus();
                return;
            }

            if (contrasena.Length < 8 ||
                contrasena.Length > 100)
            {
                MostrarErrorFormulario(
                    "La contraseña debe tener entre 8 y 100 caracteres.");

                TxtContrasena.Focus();
                return;
            }
        }

        // Validar rol seleccionado
        if (PickerRol.SelectedItem is not RolDto rol)
        {
            MostrarErrorFormulario(
                "Debe seleccionar un rol.");

            return;
        }

        // Validar institución seleccionada
        if (PickerInstitucion.SelectedItem
            is not InstitucionDto institucion)
        {
            MostrarErrorFormulario(
                "Debe seleccionar una institución.");

            return;
        }

        try
        {
            CambiarEstadoCarga(true);

            if (editando)
            {
                await _usuarioService.ActualizarUsuarioAsync(
                    _idUsuarioEdicion,
                    nombre,
                    correo,
                    rol.IdRol,
                    institucion.IdInstitucion,
                    SwitchEstado.IsToggled);
            }
            else
            {
                await _usuarioService.CrearUsuarioAsync(
                    nombre,
                    correo,
                    contrasena,
                    rol.IdRol,
                    institucion.IdInstitucion);
            }
        }
        catch (Exception ex)
        {
            MostrarErrorFormulario(
                ObtenerMensajeError(ex));

            return;
        }
        finally
        {
            CambiarEstadoCarga(false);
        }

        CerrarFormulario();

        await DisplayAlertAsync(
            editando
                ? "Usuario actualizado"
                : "Registro exitoso",
            editando
                ? "Los datos del usuario se actualizaron correctamente."
                : "El usuario se registró correctamente.",
            "Aceptar");

        await CargarUsuariosAsync();
    }

    // Mostrar errores de validación
    private void MostrarErrorFormulario(
        string mensaje)
    {
        LblErrorFormulario.Text = mensaje;
        LblErrorFormulario.IsVisible = true;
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
                "La solicitud fue cancelada o superó el tiempo de espera.",

            HttpRequestException httpEx
                when httpEx.StatusCode.HasValue =>
                httpEx.Message,

            HttpRequestException =>
                "No fue posible conectar con el servidor.",

            _ =>
                "Ocurrió un error durante la operación."
        };
    }

    // Cancelar formulario
    private void OnCancelarClicked(
        object sender,
        EventArgs e)
    {
        if (_ocupado)
            return;

        CerrarFormulario();
    }

    // Actualizar listado
    private async void OnActualizarClicked(
        object sender,
        EventArgs e)
    {
        await CargarUsuariosAsync();
    }

    // Regresar al Dashboard
    private async void OnVolverClicked(
        object sender,
        EventArgs e)
    {
        if (_ocupado)
            return;

        if (PanelFormulario.IsVisible)
        {
            CerrarFormulario();
            return;
        }

        await Shell.Current.GoToAsync("..");
    }
}

// Modelo exclusivo para la presentación del listado
public class UsuarioFila
{
    public int Numero { get; set; }

    public int IdUsuario { get; set; }

    public string Nombre { get; set; } =
        string.Empty;

    public string Correo { get; set; } =
        string.Empty;

    public string NombreRol { get; set; } =
        string.Empty;

    public string NombreInstitucion { get; set; } =
        string.Empty;

    public bool Estado { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string EstadoTexto =>
        Estado ? "Activo" : "Inactivo";

    public Color ColorEstado =>
        Estado
            ? Color.FromArgb("#15803D")
            : Color.FromArgb("#B91C1C");

    public Color FondoEstado =>
        Estado
            ? Color.FromArgb("#DCFCE7")
            : Color.FromArgb("#FEE2E2");

    public string FechaTexto =>
        $"Registrado el {FechaCreacion:dd/MM/yyyy}";
}