using ExpedienT.Mobile.Models.Categorias;
using ExpedienT.Mobile.Models.Documentos;
using ExpedienT.Mobile.Services.Categorias;
using ExpedienT.Mobile.Services.Documentos;
using ExpedienT.Mobile.Services.Expedientes;
using Microsoft.Maui.Storage;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ExpedienT.Mobile.ViewModels.Documentos;

public class DocumentoItemViewModel
{
    public DocumentoDto Documento { get; set; } = new();

    public string NombreArchivo => Documento.NombreArchivo;

    public string Categoria { get; set; } = "Sin categoría";

    public string TipoArchivo => Documento.TipoArchivo.ToUpperInvariant();

    public string Tamano
    {
        get
        {
            if (!Documento.TamanoBytes.HasValue)
                return "Tamaño no disponible";

            double bytes = Documento.TamanoBytes.Value;

            if (bytes >= 1024 * 1024)
                return $"{bytes / (1024 * 1024):0.##} MB";

            if (bytes >= 1024)
                return $"{bytes / 1024:0.##} KB";

            return $"{bytes:0} bytes";
        }
    }

    public string FechaCarga =>
        Documento.FechaCarga.ToString("dd/MM/yyyy");

    public string FechaVencimiento =>
        Documento.FechaVencimiento?.ToString("dd/MM/yyyy")
        ?? "Sin vencimiento";

    public string Descripcion =>
        string.IsNullOrWhiteSpace(Documento.Descripcion)
            ? "Sin descripción"
            : Documento.Descripcion;
}

public class DocumentosViewModel : INotifyPropertyChanged
{
    private readonly DocumentoService _documentoService;
    private readonly CategoriaService _categoriaService;
    private readonly ExpedienteService _expedienteService;

    private int _idExpediente;
    private string _codigoExpediente = string.Empty;
    private string _nombreExpediente = string.Empty;
    private string _terminoBusqueda = string.Empty;
    private bool _isBusy;
    private string _mensajeError = string.Empty;

    private bool _isFormularioVisible;
    private bool _esEdicion;
    private CategoriaDto? _categoriaSeleccionada;
    private string _descripcionNueva = string.Empty;
    private bool _tieneFechaVencimiento;
    private DateTime _fechaVencimientoNueva = DateTime.Today;
    private string _nombreArchivoSeleccionado = "Ningún archivo seleccionado";
    private string _nombreArchivoEditable = string.Empty;

    private int _idDocumentoEdicion;

    private List<DocumentoItemViewModel> _documentosOriginales = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<DocumentoItemViewModel> Documentos { get; } = new();

    public ObservableCollection<CategoriaDto> Categorias { get; } = new();

    public string CodigoExpediente
    {
        get => _codigoExpediente;
        set { _codigoExpediente = value; OnPropertyChanged(); }
    }

    public string NombreExpediente
    {
        get => _nombreExpediente;
        set { _nombreExpediente = value; OnPropertyChanged(); }
    }

    public string TerminoBusqueda
    {
        get => _terminoBusqueda;
        set
        {
            _terminoBusqueda = value;
            OnPropertyChanged();
            AplicarFiltro();
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            _isBusy = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(NoEstaOcupado));
        }
    }

    public bool NoEstaOcupado => !IsBusy;

    public string MensajeError
    {
        get => _mensajeError;
        set
        {
            _mensajeError = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HayError));
        }
    }

    public bool HayError => !string.IsNullOrWhiteSpace(MensajeError);

    public int CantidadDocumentos => Documentos.Count;

    public string TextoCantidadDocumentos =>
        CantidadDocumentos == 1
            ? "1 documento adjunto"
            : $"{CantidadDocumentos} documentos adjuntos";

    public bool HayDocumentos => Documentos.Count > 0;

    public bool NoHayDocumentos => !HayDocumentos && !IsBusy && !HayError;

    public bool IsFormularioVisible
    {
        get => _isFormularioVisible;
        set { _isFormularioVisible = value; OnPropertyChanged(); }
    }

    public bool EsEdicion
    {
        get => _esEdicion;
        set
        {
            _esEdicion = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TituloFormulario));
            OnPropertyChanged(nameof(TextoBotonGuardar));
            OnPropertyChanged(nameof(MostrarSelectorArchivo));
            OnPropertyChanged(nameof(MostrarNombreArchivoEditable));
        }
    }

    public string TituloFormulario =>
        EsEdicion ? "Editar documento" : "Agregar documento";

    public string TextoBotonGuardar =>
        EsEdicion ? "Guardar cambios" : "Registrar";

    public bool MostrarSelectorArchivo => !EsEdicion;

    public bool MostrarNombreArchivoEditable => EsEdicion;

    public CategoriaDto? CategoriaSeleccionada
    {
        get => _categoriaSeleccionada;
        set { _categoriaSeleccionada = value; OnPropertyChanged(); }
    }

    public string DescripcionNueva
    {
        get => _descripcionNueva;
        set { _descripcionNueva = value; OnPropertyChanged(); }
    }

    public bool TieneFechaVencimiento
    {
        get => _tieneFechaVencimiento;
        set
        {
            _tieneFechaVencimiento = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(MostrarFechaVencimiento));
        }
    }

    public bool MostrarFechaVencimiento => TieneFechaVencimiento;

    public DateTime FechaVencimientoNueva
    {
        get => _fechaVencimientoNueva;
        set { _fechaVencimientoNueva = value; OnPropertyChanged(); }
    }

    public string NombreArchivoSeleccionado
    {
        get => _nombreArchivoSeleccionado;
        set { _nombreArchivoSeleccionado = value; OnPropertyChanged(); }
    }

    public string NombreArchivoEditable
    {
        get => _nombreArchivoEditable;
        set { _nombreArchivoEditable = value; OnPropertyChanged(); }
    }

    public Command RecargarCommand { get; }

    public DocumentosViewModel(
        DocumentoService documentoService,
        CategoriaService categoriaService,
        ExpedienteService expedienteService)
    {
        _documentoService = documentoService;
        _categoriaService = categoriaService;
        _expedienteService = expedienteService;

        RecargarCommand = new Command(
            async () => await CargarAsync(_idExpediente));
    }

    public async Task CargarAsync(int idExpediente)
    {
        if (IsBusy)
            return;

        if (idExpediente <= 0)
        {
            MensajeError = "No se recibió un expediente válido.";
            return;
        }

        try
        {
            IsBusy = true;
            MensajeError = string.Empty;
            _idExpediente = idExpediente;

            var expedienteTask =
                _expedienteService.ObtenerExpedientePorIdAsync(idExpediente);

            var documentosTask =
                _documentoService.ObtenerDocumentosPorExpedienteAsync(idExpediente);

            var categoriasTask =
                _categoriaService.ObtenerCategoriasAsync();

            await Task.WhenAll(
                expedienteTask,
                documentosTask,
                categoriasTask);

            var expediente = await expedienteTask;
            var documentos = await documentosTask;
            var categorias = await categoriasTask;

            CodigoExpediente = expediente.Codigo;
            NombreExpediente = expediente.Nombre;

            Categorias.Clear();

            foreach (var categoria in categorias)
                Categorias.Add(categoria);

            var categoriasPorId = categorias.ToDictionary(
                categoria => categoria.IdCategoria,
                categoria => categoria.NombreCategoria);

            _documentosOriginales = documentos.Select(documento =>
                new DocumentoItemViewModel
                {
                    Documento = documento,
                    Categoria = categoriasPorId.TryGetValue(
                        documento.IdCategoria,
                        out var nombreCategoria)
                            ? nombreCategoria
                            : "Categoría no disponible"
                }).ToList();

            AplicarFiltro();
        }
        catch (UnauthorizedAccessException ex)
        {
            MensajeError = ex.Message;
        }
        catch (KeyNotFoundException ex)
        {
            MensajeError = ex.Message;
        }
        catch (HttpRequestException)
        {
            MensajeError =
                "No fue posible consultar los documentos. Intenta nuevamente.";
        }
        catch (Exception)
        {
            MensajeError =
                "Ocurrió un error inesperado al cargar los documentos.";
        }
        finally
        {
            IsBusy = false;
            ActualizarEstadoLista();
        }
    }

    public void AbrirFormulario()
    {
        MensajeError = string.Empty;
        RestablecerFormulario();

        EsEdicion = false;
        IsFormularioVisible = true;
    }

    public void AbrirFormularioEdicion(DocumentoItemViewModel documento)
    {
        if (documento.Documento.IdDocumento <= 0)
            return;

        MensajeError = string.Empty;

        EsEdicion = true;
        _idDocumentoEdicion = documento.Documento.IdDocumento;

        CategoriaSeleccionada = Categorias.FirstOrDefault(
            categoria =>
                categoria.IdCategoria == documento.Documento.IdCategoria);

        NombreArchivoEditable = documento.Documento.NombreArchivo;
        DescripcionNueva = documento.Documento.Descripcion ?? string.Empty;

        TieneFechaVencimiento =
            documento.Documento.FechaVencimiento.HasValue;

        FechaVencimientoNueva =
            documento.Documento.FechaVencimiento?.Date ?? DateTime.Today;

        IsFormularioVisible = true;
    }

    public void CerrarFormulario()
    {
        IsFormularioVisible = false;
        MensajeError = string.Empty;
        RestablecerFormulario();
    }

    private void RestablecerFormulario()
    {
        EsEdicion = false;
        _idDocumentoEdicion = 0;

        CategoriaSeleccionada = null;
        DescripcionNueva = string.Empty;
        TieneFechaVencimiento = false;
        FechaVencimientoNueva = DateTime.Today;

        NombreArchivoSeleccionado = "Ningún archivo seleccionado";
        NombreArchivoEditable = string.Empty;
    }

    public async Task<bool> GuardarDocumentoAsync(FileResult? archivo)
    {
        if (EsEdicion)
            return await ActualizarDocumentoAsync();

        return await RegistrarDocumentoAsync(archivo);
    }

    private async Task<bool> RegistrarDocumentoAsync(FileResult? archivo)
    {
        if (_idExpediente <= 0)
        {
            MensajeError = "No se recibió un expediente válido.";
            return false;
        }

        if (CategoriaSeleccionada is null)
        {
            MensajeError = "Debes seleccionar una categoría.";
            return false;
        }

        if (archivo is null)
        {
            MensajeError = "Debes seleccionar un archivo.";
            return false;
        }

        try
        {
            MensajeError = string.Empty;
            IsBusy = true;

            await _documentoService.CrearDocumentoAsync(
                new CrearDocumentoDto
                {
                    IdExpediente = _idExpediente,
                    IdCategoria = CategoriaSeleccionada.IdCategoria,
                    Descripcion = string.IsNullOrWhiteSpace(DescripcionNueva)
                        ? null
                        : DescripcionNueva.Trim(),
                    FechaVencimiento = TieneFechaVencimiento
                        ? FechaVencimientoNueva
                        : null
                },
                archivo);

            IsBusy = false;

            CerrarFormulario();

            await CargarAsync(_idExpediente);

            return !HayError;
        }
        catch (UnauthorizedAccessException ex)
        {
            MensajeError = ex.Message;
        }
        catch (ArgumentException ex)
        {
            MensajeError = ex.Message;
        }
        catch (HttpRequestException)
        {
            MensajeError =
                "No fue posible registrar el documento. Intenta nuevamente.";
        }
        catch (Exception)
        {
            MensajeError =
                "Ocurrió un error inesperado al registrar el documento.";
        }
        finally
        {
            IsBusy = false;
        }

        return false;
    }

    private async Task<bool> ActualizarDocumentoAsync()
    {
        if (_idDocumentoEdicion <= 0)
        {
            MensajeError = "No se identificó el documento que deseas editar.";
            return false;
        }

        if (CategoriaSeleccionada is null)
        {
            MensajeError = "Debes seleccionar una categoría.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(NombreArchivoEditable))
        {
            MensajeError = "Debes indicar el nombre del documento.";
            return false;
        }

        if (NombreArchivoEditable.Trim().Length > 255)
        {
            MensajeError = "El nombre del documento no puede superar los 255 caracteres.";
            return false;
        }

        try
        {
            IsBusy = true;
            MensajeError = string.Empty;

            var datos = new ActualizarDocumentoDto
            {
                IdCategoria = CategoriaSeleccionada.IdCategoria,
                NombreArchivo = NombreArchivoEditable.Trim(),
                Descripcion = string.IsNullOrWhiteSpace(DescripcionNueva)
                    ? null
                    : DescripcionNueva.Trim(),
                FechaVencimiento = TieneFechaVencimiento
                    ? FechaVencimientoNueva
                    : null
            };

            await _documentoService.ActualizarDocumentoAsync(
                _idDocumentoEdicion,
                datos);

            var documentoOriginal = _documentosOriginales.FirstOrDefault(
                item => item.Documento.IdDocumento == _idDocumentoEdicion);

            if (documentoOriginal is not null)
            {
                documentoOriginal.Documento.IdCategoria = datos.IdCategoria;
                documentoOriginal.Documento.NombreArchivo = datos.NombreArchivo;
                documentoOriginal.Documento.Descripcion = datos.Descripcion;
                documentoOriginal.Documento.FechaVencimiento =
                    datos.FechaVencimiento;

                documentoOriginal.Categoria =
                    CategoriaSeleccionada.NombreCategoria;

                var indice = _documentosOriginales.IndexOf(documentoOriginal);

                _documentosOriginales[indice] =
                    new DocumentoItemViewModel
                    {
                        Documento = documentoOriginal.Documento,
                        Categoria = documentoOriginal.Categoria
                    };
            }

            CerrarFormulario();
            AplicarFiltro();

            return true;
        }
        catch (UnauthorizedAccessException ex)
        {
            MensajeError = ex.Message;
        }
        catch (KeyNotFoundException ex)
        {
            MensajeError = ex.Message;
        }
        catch (ArgumentException ex)
        {
            MensajeError = ex.Message;
        }
        catch (HttpRequestException)
        {
            MensajeError =
                "No fue posible actualizar el documento. Intenta nuevamente.";
        }
        catch (Exception)
        {
            MensajeError =
                "Ocurrió un error inesperado al actualizar el documento.";
        }
        finally
        {
            IsBusy = false;
        }

        return false;
    }

    private void AplicarFiltro()
    {
        var termino = TerminoBusqueda.Trim();

        var resultado = string.IsNullOrWhiteSpace(termino)
            ? _documentosOriginales
            : _documentosOriginales.Where(item =>
                item.NombreArchivo.Contains(
                    termino,
                    StringComparison.OrdinalIgnoreCase) ||
                item.Categoria.Contains(
                    termino,
                    StringComparison.OrdinalIgnoreCase) ||
                (item.Documento.Descripcion?.Contains(
                    termino,
                    StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();

        Documentos.Clear();

        foreach (var documento in resultado)
            Documentos.Add(documento);

        ActualizarEstadoLista();
    }


    public async Task DescargarDocumentoAsync(
        DocumentoItemViewModel documento)
    {
        if (documento.Documento.IdDocumento <= 0)
        {
            MensajeError = "No se identificó el documento solicitado.";
            return;
        }

        try
        {
            IsBusy = true;
            MensajeError = string.Empty;

            // Descargar el documento desde la API.
            var archivo = await _documentoService.DescargarDocumentoAsync(
                documento.Documento.IdDocumento);

            if (archivo.Contenido is null || archivo.Contenido.Length == 0)
            {
                MensajeError = "El documento no contiene información para descargar.";
                return;
            }

            // Obtener un nombre de archivo seguro.
            var nombreSeguro = Path.GetFileName(archivo.NombreArchivo);

            if (string.IsNullOrWhiteSpace(nombreSeguro))
                nombreSeguro = $"documento_{documento.Documento.IdDocumento}";

            // Guardar temporalmente el archivo en el dispositivo.
            var ruta = Path.Combine(
                FileSystem.CacheDirectory,
                nombreSeguro);

            await File.WriteAllBytesAsync(ruta, archivo.Contenido);

            // Intentar abrirlo con una aplicación compatible.
            bool abierto = await Launcher.Default.OpenAsync(
                new OpenFileRequest
                {
                    Title = nombreSeguro,
                    File = new ReadOnlyFile(ruta)
                });

            if (!abierto)
            {
                MensajeError =
                    "No se encontró una aplicación compatible para abrir este documento. " +
                    "Instala una aplicación que permita visualizar este tipo de archivo.";
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            MensajeError = ex.Message;
        }
        catch (KeyNotFoundException ex)
        {
            MensajeError = ex.Message;
        }
        catch (HttpRequestException)
        {
            MensajeError =
                "No fue posible descargar el documento. " +
                "Verifica tu conexión con el servidor e inténtalo nuevamente.";
        }
        catch (Microsoft.Maui.ApplicationModel.FeatureNotSupportedException)
        {
            MensajeError =
                "Este dispositivo no admite la apertura de este tipo de archivo.";
        }
        catch (IOException)
        {
            MensajeError =
                "No fue posible guardar el documento temporalmente en el dispositivo.";
        }
        catch (Exception)
        {
            MensajeError =
                "Ocurrió un problema al intentar abrir el documento. " +
                "Verifica que tengas una aplicación compatible.";
        }
        finally
        {
            IsBusy = false;
        }
    }


    public async Task<bool> EliminarDocumentoAsync(
        DocumentoItemViewModel documento)
    {
        if (documento.Documento.IdDocumento <= 0)
            return false;

        try
        {
            IsBusy = true;
            MensajeError = string.Empty;

            await _documentoService.EliminarDocumentoAsync(
                documento.Documento.IdDocumento);

            _documentosOriginales.RemoveAll(item =>
                item.Documento.IdDocumento ==
                documento.Documento.IdDocumento);

            AplicarFiltro();

            return true;
        }
        catch (UnauthorizedAccessException ex)
        {
            MensajeError = ex.Message;
        }
        catch (KeyNotFoundException ex)
        {
            MensajeError = ex.Message;
        }
        catch (HttpRequestException)
        {
            MensajeError = "No fue posible eliminar el documento.";
        }
        catch (Exception)
        {
            MensajeError =
                "Ocurrió un error inesperado al eliminar el documento.";
        }
        finally
        {
            IsBusy = false;
            ActualizarEstadoLista();
        }

        return false;
    }

    private void ActualizarEstadoLista()
    {
        OnPropertyChanged(nameof(CantidadDocumentos));
        OnPropertyChanged(nameof(TextoCantidadDocumentos));
        OnPropertyChanged(nameof(HayDocumentos));
        OnPropertyChanged(nameof(NoHayDocumentos));
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
