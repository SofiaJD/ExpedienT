using ExpedienT.Mobile.Models.Expedientes;
using ExpedienT.Mobile.ViewModels.Expedientes;
using ExpedienT.Mobile.Views.Documentos;

namespace ExpedienT.Mobile.Views.Expedientes;

public partial class ExpedientesPage : ContentPage, IQueryAttributable
{
    private readonly ExpedienteViewModel _viewModel;

    private bool _modoCarga;
    private bool _modoDocumentos;
    private bool _navegando;

    public ExpedientesPage(ExpedienteViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        _modoCarga =
            query.TryGetValue("ModoCarga", out var valorCarga)
            && bool.TryParse(
                valorCarga?.ToString(),
                out var carga)
            && carga;

        _modoDocumentos =
            query.TryGetValue(
                "ModoDocumentos",
                out var valorDocumentos)
            && bool.TryParse(
                valorDocumentos?.ToString(),
                out var documentos)
            && documentos;
    }

    public void ActivarModoDocumentos()
    {
        _modoCarga = false;
        _modoDocumentos = true;
    }

    public void ActivarModoExpedientes()
    {
        _modoCarga = false;
        _modoDocumentos = false;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.CargarAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _modoCarga = false;
        _modoDocumentos = false;
    }

    private async void OnCrearExpedienteClicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(CrearExpedientePage));
    }

    private async void OnExpedienteTapped(
        object sender,
        TappedEventArgs e)
    {
        if (_navegando)
            return;

        if (sender is not Border border ||
            border.BindingContext is not ExpedienteDto expediente)
            return;

        try
        {
            _navegando = true;

            // Consultar documentos o abrir formulario de carga
            if (_modoCarga || _modoDocumentos)
            {
                await Shell.Current.GoToAsync(
                    nameof(DocumentosPage),
                    new ShellNavigationQueryParameters
                    {
                        {
                            "IdExpediente",
                            expediente.IdExpediente
                        },
                        {
                            "AbrirFormulario",
                            _modoCarga
                        }
                    });

                return;
            }

            // Consultar detalles del expediente
            await Shell.Current.GoToAsync(
                nameof(DetalleExpedientePage),
                new Dictionary<string, object>
                {
                    {
                        "IdExpediente",
                        expediente.IdExpediente
                    }
                });
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Error de navegación",
                "No fue posible abrir la información del expediente.",
                "Aceptar");
        }
        finally
        {
            _navegando = false;
        }
    }
}