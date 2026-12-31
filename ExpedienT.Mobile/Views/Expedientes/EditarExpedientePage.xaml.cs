using ExpedienT.Mobile.Models.Expedientes;
using ExpedienT.Mobile.ViewModels.Expedientes;

namespace ExpedienT.Mobile.Views.Expedientes;

public partial class EditarExpedientePage : ContentPage, IQueryAttributable
{
    private readonly EditarExpedienteViewModel _viewModel;

    public EditarExpedientePage(
        EditarExpedienteViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;

        _viewModel.ActualizacionCompletada +=
            OnActualizacionCompletada;
    }

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("Expediente", out var valor) &&
            valor is ExpedienteDto expediente)
        {
            _viewModel.CargarExpediente(expediente);
        }
    }

    private async void OnActualizacionCompletada()
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            await DisplayAlertAsync(
                "Actualización exitosa",
                "Los datos del expediente fueron actualizados correctamente.",
                "Aceptar");

            await Shell.Current.GoToAsync("..");
        });
    }

    private async void OnVolverClicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _viewModel.ActualizacionCompletada -=
            OnActualizacionCompletada;
    }
}
