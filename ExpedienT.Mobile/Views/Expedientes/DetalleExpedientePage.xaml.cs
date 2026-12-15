
using ExpedienT.Mobile.Services.Expedientes;
using ExpedienT.Mobile.ViewModels.Expedientes;
using ExpedienT.Mobile.Views.Documentos;

namespace ExpedienT.Mobile.Views.Expedientes;

public partial class DetalleExpedientePage : ContentPage, IQueryAttributable
{
    private readonly DetalleExpedienteViewModel _viewModel;
    private readonly ExpedienteService _expedienteService;

    private int _idExpediente;
    private bool _eliminando;

    public DetalleExpedientePage(
        DetalleExpedienteViewModel viewModel,
        ExpedienteService expedienteService)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _expedienteService = expedienteService;

        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("IdExpediente", out var valor))
            _idExpediente = Convert.ToInt32(valor);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_idExpediente > 0)
            await _viewModel.CargarAsync(_idExpediente);
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnEditarClicked(object sender, EventArgs e)
    {
        if (_viewModel.Expediente is null)
            return;

        await Shell.Current.GoToAsync(
            nameof(EditarExpedientePage),
            new Dictionary<string, object>
            {
                { "Expediente", _viewModel.Expediente }
            });
    }

    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        if (_eliminando || _idExpediente <= 0)
            return;

        bool confirmar = await DisplayAlertAsync(
            "Eliminar expediente",
            "¿Está seguro de que desea eliminar este expediente? Esta acción cambiará su estado y dejará de aparecer en el listado.",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
            return;

        try
        {
            _eliminando = true;

            await _expedienteService.EliminarExpedienteAsync(
                _idExpediente);

            await DisplayAlertAsync(
                "Expediente eliminado",
                "El expediente se eliminó correctamente.",
                "Aceptar");

            await Shell.Current.GoToAsync("//expedientes");
        }
        catch (UnauthorizedAccessException ex)
        {
            await DisplayAlertAsync(
                "Sesión no válida",
                ex.Message,
                "Aceptar");
        }
        catch (KeyNotFoundException ex)
        {
            await DisplayAlertAsync(
                "Expediente no encontrado",
                ex.Message,
                "Aceptar");
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync(
                "Error de conexión",
                "No fue posible comunicarse con el servidor. Intente nuevamente.",
                "Aceptar");
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Error",
                "Ocurrió un error al intentar eliminar el expediente.",
                "Aceptar");
        }
        finally
        {
            _eliminando = false;
        }
    }

    private async void OnDocumentosClicked(object sender, EventArgs e)
    {
        if (_viewModel.Expediente is null ||
            _viewModel.Expediente.IdExpediente <= 0)
            return;

        await Shell.Current.GoToAsync(
            nameof(DocumentosPage),
            new Dictionary<string, object>
            {
                { "IdExpediente", _viewModel.Expediente.IdExpediente }
            });
    }
}
