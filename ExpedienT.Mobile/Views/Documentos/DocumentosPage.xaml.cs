using ExpedienT.Mobile.Services;
using ExpedienT.Mobile.Services.Autenticacion;
using ExpedienT.Mobile.ViewModels.Documentos;
using Microsoft.Maui.Storage;

namespace ExpedienT.Mobile.Views.Documentos;

public partial class DocumentosPage : ContentPage, IQueryAttributable
{
    private readonly DocumentosViewModel _viewModel;
    private readonly DispositivoService _dispositivoService;
    private readonly AuthService _authService;
    private int _idExpediente;
    private bool _cargando;
    private FileResult? _archivoSeleccionado;

    public DocumentosPage(
        DocumentosViewModel viewModel,
        DispositivoService dispositivoService,
        AuthService authService)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _dispositivoService = dispositivoService;
        _authService = authService;
        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("IdExpediente", out var valor) &&
            int.TryParse(valor?.ToString(), out var id))
        {
            _idExpediente = id;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_cargando || _idExpediente <= 0)
            return;

        try
        {
            _cargando = true;
            await _viewModel.CargarAsync(_idExpediente);
        }
        finally
        {
            _cargando = false;
        }
    }

    private async void OnVolverClicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void OnAgregarDocumentoClicked(
        object sender,
        EventArgs e)
    {
        _archivoSeleccionado = null;
        _viewModel.AbrirFormulario();
    }

    private void OnEditarDocumentoClicked(
        object sender,
        EventArgs e)
    {
        if (sender is not Button boton ||
            boton.CommandParameter is not DocumentoItemViewModel documento)
            return;

        _archivoSeleccionado = null;
        _viewModel.AbrirFormularioEdicion(documento);
    }

    private async void OnSeleccionarArchivoClicked(
        object sender,
        EventArgs e)
    {
        try
        {
            var archivo = await FilePicker.Default.PickAsync(
                new PickOptions
                {
                    PickerTitle = "Selecciona un documento",
                    FileTypes = new FilePickerFileType(
                        new Dictionary<DevicePlatform, IEnumerable<string>>
                        {
                            {
                                DevicePlatform.Android,
                                new[]
                                {
                                    "application/pdf",
                                    "image/jpeg",
                                    "image/png"
                                }
                            },
                            {
                                DevicePlatform.WinUI,
                                new[]
                                {
                                    ".pdf",
                                    ".jpg",
                                    ".jpeg",
                                    ".png"
                                }
                            }
                        })
                });

            if (archivo is null)
                return;

            var extension = Path.GetExtension(archivo.FileName);

            var permitidas = new[]
            {
                ".pdf", ".jpg", ".jpeg", ".png"
            };

            if (!permitidas.Contains(
                extension,
                StringComparer.OrdinalIgnoreCase))
            {
                await DisplayAlertAsync(
                    "Formato no permitido",
                    "Selecciona un archivo PDF, JPG o PNG.",
                    "Aceptar");

                return;
            }

            _archivoSeleccionado = archivo;
            _viewModel.NombreArchivoSeleccionado = archivo.FileName;
            _viewModel.MensajeError = string.Empty;
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Error",
                "No fue posible seleccionar el archivo.",
                "Aceptar");
        }
    }

    // NUEVO (Punto 2): Capturar documento directamente con la cámara del dispositivo
    private async void OnTomarFotoClicked(
        object sender,
        EventArgs e)
    {
        try
        {
            var foto = await _dispositivoService.TomarFotoDocumentoAsync();
            if (foto is null)
                return;

            _archivoSeleccionado = foto;
            _viewModel.NombreArchivoSeleccionado = foto.FileName;
            _viewModel.MensajeError = string.Empty;
            _dispositivoService.NotificarVibracionExito();
        }
        catch (PermissionException ex)
        {
            await DisplayAlertAsync("Permiso requerido", ex.Message, "Aceptar");
        }
        catch (NotSupportedException ex)
        {
            await DisplayAlertAsync("No disponible", ex.Message, "Aceptar");
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Error", "No fue posible capturar la fotografía.", "Aceptar");
        }
    }

    private async void OnGuardarDocumentoClicked(
        object sender,
        EventArgs e)
    {
        bool editando = _viewModel.EsEdicion;

        bool guardado =
            await _viewModel.GuardarDocumentoAsync(_archivoSeleccionado);

        if (guardado)
        {
            _archivoSeleccionado = null;
            _dispositivoService.NotificarVibracionExito(); // Mejora UX

            await DisplayAlertAsync(
                editando ? "Documento actualizado" : "Documento registrado",
                editando
                    ? "Los cambios del documento se guardaron correctamente."
                    : "El documento se adjuntó correctamente al expediente.",
                "Aceptar");
        }
        else if (_viewModel.HayError)
        {
            await DisplayAlertAsync(
                "No se pudo guardar",
                _viewModel.MensajeError,
                "Aceptar");
        }
    }

    private void OnCancelarRegistroClicked(
        object sender,
        EventArgs e)
    {
        _archivoSeleccionado = null;
        _viewModel.CerrarFormulario();
    }

    private async void OnDescargarClicked(
        object sender,
        EventArgs e)
    {
        if (sender is not Button boton ||
            boton.CommandParameter is not DocumentoItemViewModel documento)
            return;

        await _viewModel.DescargarDocumentoAsync(documento);

        if (_viewModel.HayError)
        {
            await DisplayAlertAsync(
                "No se pudo abrir el documento",
                _viewModel.MensajeError,
                "Aceptar");
        }
    }

    private async void OnEliminarClicked(
        object sender,
        EventArgs e)
    {
        // Control de acceso por rol (Punto 1)
        if (!_authService.EsAdministrador)
        {
            await DisplayAlertAsync(
                "Acceso denegado",
                "Solo los usuarios con rol de Administrador pueden eliminar documentos.",
                "Entendido");
            return;
        }

        if (sender is not Button boton ||
            boton.CommandParameter is not DocumentoItemViewModel documento)
            return;

        bool confirmar = await DisplayAlertAsync(
            "Eliminar documento",
            $"¿Está seguro de que desea eliminar \"{documento.NombreArchivo}\"?",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
            return;

        bool eliminado =
            await _viewModel.EliminarDocumentoAsync(documento);

        if (eliminado)
        {
            _dispositivoService.NotificarVibracionExito(); // Mejora UX

            await DisplayAlertAsync(
                "Documento eliminado",
                "El documento se eliminó correctamente.",
                "Aceptar");
        }
        else
        {
            await DisplayAlertAsync(
                "No se pudo eliminar",
                _viewModel.MensajeError,
                "Aceptar");
        }
    }
}
