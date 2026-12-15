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
}
