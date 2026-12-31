using ExpedienT.Mobile.Models.Expedientes;
using ExpedienT.Mobile.ViewModels.Expedientes;

namespace ExpedienT.Mobile.Views.Expedientes;

public partial class ExpedientesPage : ContentPage
{
    private readonly ExpedienteViewModel _viewModel;

    public ExpedientesPage(ExpedienteViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.CargarAsync();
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
        if (sender is not Border border ||
            border.BindingContext is not ExpedienteDto expediente)
            return;

        await Shell.Current.GoToAsync(
            nameof(DetalleExpedientePage),
            new Dictionary<string, object>
            {
            { "IdExpediente", expediente.IdExpediente }
            });
    }

}
