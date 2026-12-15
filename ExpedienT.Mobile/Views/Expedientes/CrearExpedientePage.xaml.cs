using ExpedienT.Mobile.ViewModels.Expedientes;

namespace ExpedienT.Mobile.Views.Expedientes;

public partial class CrearExpedientePage : ContentPage
{
    private readonly CrearExpedienteViewModel _viewModel;

    public CrearExpedientePage(
        CrearExpedienteViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;

        _viewModel.RegistroCompletado += OnRegistroCompletado;
    }

    private async void OnRegistroCompletado()
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            await DisplayAlertAsync(
                "Registro exitoso",
                "El expediente fue registrado correctamente.",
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

        _viewModel.RegistroCompletado -= OnRegistroCompletado;
    }
}
