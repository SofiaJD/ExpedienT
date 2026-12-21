using ExpedienT.Mobile.Services.Categorias;
using System.Globalization;
using System.Linq;
using System.Net.Http;

namespace ExpedienT.Mobile.Views.Categorias;

public partial class CategoriasPage : ContentPage
{
    private readonly CategoriaService _categoriaService;

    private bool _ocupado;
    private int _idCategoriaEdicion;

    public CategoriasPage(
        CategoriaService categoriaService)
    {
        InitializeComponent();

        _categoriaService = categoriaService;
    }

    // Cargar las categorías al abrir la pantalla
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!PanelFormulario.IsVisible)
        {
            await CargarCategoriasAsync();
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
        BtnNuevaCategoria.IsEnabled = !ocupado;
        BtnGuardar.IsEnabled = !ocupado;
        BtnCancelar.IsEnabled = !ocupado;
        BtnVolver.IsEnabled = !ocupado;

        ListaCategorias.IsEnabled = !ocupado;

        TxtNombre.IsEnabled = !ocupado;
        TxtDescripcion.IsEnabled = !ocupado;
    }

    // Consultar las categorías
    private async Task CargarCategoriasAsync()
    {
        if (_ocupado)
            return;

        try
        {
            CambiarEstadoCarga(true);

            LblError.IsVisible = false;
            ListaCategorias.IsVisible = false;
            LblTotalCategorias.Text = "—";

            var categorias =
                await _categoriaService
                    .ObtenerCategoriasAsync();

            var comparador = StringComparer.Create(
                CultureInfo.GetCultureInfo("es-DO"),
                true);

            // Orden alfabético y numeración consecutiva
            var categoriasOrdenadas = categorias
                .OrderBy(
                    categoria => categoria.NombreCategoria,
                    comparador)
                .ThenBy(categoria => categoria.IdCategoria)
                .Select((categoria, indice) =>
                    new CategoriaFila
                    {
                        Numero = indice + 1,

                        IdCategoria =
                            categoria.IdCategoria,

                        NombreCategoria =
                            categoria.NombreCategoria,

                        Descripcion =
                            string.IsNullOrWhiteSpace(
                                categoria.Descripcion)
                            ? "Sin descripción"
                            : categoria.Descripcion
                    })
                .ToList();

            ListaCategorias.ItemsSource =
                categoriasOrdenadas;

            LblTotalCategorias.Text =
                categoriasOrdenadas.Count.ToString();

            ListaCategorias.IsVisible = true;
        }
        catch (Exception ex)
        {
            LblError.Text = ObtenerMensajeError(ex);
            LblError.IsVisible = true;

            ListaCategorias.IsVisible = false;
            LblTotalCategorias.Text = "—";
        }
        finally
        {
            CambiarEstadoCarga(false);
        }
    }

    // Abrir formulario para crear una categoría
    private void OnNuevaCategoriaClicked(
        object sender,
        EventArgs e)
    {
        if (_ocupado)
            return;

        _idCategoriaEdicion = 0;

        TxtNombre.Text = string.Empty;
        TxtDescripcion.Text = string.Empty;

        LblTituloFormulario.Text = "Nueva categoría";
        BtnGuardar.Text = "Guardar";

        MostrarFormulario();
    }

    // Consultar y editar una categoría existente
    private async void OnEditarCategoriaClicked(
        object sender,
        EventArgs e)
    {
        if (_ocupado)
            return;

        if (sender is not Button boton ||
            boton.CommandParameter is not CategoriaFila fila)
            return;

        try
        {
            CambiarEstadoCarga(true);

            var categoria =
                await _categoriaService
                    .ObtenerCategoriaPorIdAsync(
                        fila.IdCategoria);

            _idCategoriaEdicion = categoria.IdCategoria;

            TxtNombre.Text = categoria.NombreCategoria;

            TxtDescripcion.Text =
                categoria.Descripcion ?? string.Empty;

            LblTituloFormulario.Text =
                "Editar categoría";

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
        TxtDescripcion.Text = string.Empty;

        LblErrorFormulario.IsVisible = false;

        _idCategoriaEdicion = 0;
    }

    // Guardar o actualizar una categoría
    private async void OnGuardarClicked(
        object sender,
        EventArgs e)
    {
        if (_ocupado)
            return;

        string nombre =
            TxtNombre.Text?.Trim() ?? string.Empty;

        string descripcion =
            TxtDescripcion.Text?.Trim() ?? string.Empty;

        LblErrorFormulario.IsVisible = false;

        // Validar nombre obligatorio
        if (string.IsNullOrWhiteSpace(nombre))
        {
            MostrarErrorFormulario(
                "El nombre de la categoría es obligatorio.");

            TxtNombre.Focus();

            return;
        }

        // Validar longitud del nombre
        if (nombre.Length > 100)
        {
            MostrarErrorFormulario(
                "El nombre no puede superar los 100 caracteres.");

            return;
        }

        // Validar longitud de la descripción
        if (descripcion.Length > 250)
        {
            MostrarErrorFormulario(
                "La descripción no puede superar los 250 caracteres.");

            return;
        }

        bool editando = _idCategoriaEdicion > 0;

        try
        {
            CambiarEstadoCarga(true);

            if (editando)
            {
                await _categoriaService
                    .ActualizarCategoriaAsync(
                        _idCategoriaEdicion,
                        nombre,
                        descripcion);
            }
            else
            {
                await _categoriaService
                    .CrearCategoriaAsync(
                        nombre,
                        descripcion);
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
                ? "Categoría actualizada"
                : "Registro exitoso",
            editando
                ? "La categoría se actualizó correctamente."
                : "La categoría se registró correctamente.",
            "Aceptar");

        // Actualizar automáticamente el listado
        await CargarCategoriasAsync();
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

    // Cancelar registro o edición
    private void OnCancelarClicked(
        object sender,
        EventArgs e)
    {
        if (_ocupado)
            return;

        CerrarFormulario();
    }

    // Actualizar listado manualmente
    private async void OnActualizarClicked(
        object sender,
        EventArgs e)
    {
        await CargarCategoriasAsync();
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
public class CategoriaFila
{
    public int Numero { get; set; }

    public int IdCategoria { get; set; }

    public string NombreCategoria { get; set; } =
        string.Empty;

    public string Descripcion { get; set; } =
        string.Empty;
}