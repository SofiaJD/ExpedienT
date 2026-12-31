using ExpedienT.Mobile.ViewModels.Dashboard;
using ExpedienT.Mobile.Views.Expedientes;

namespace ExpedienT.Mobile.Views.Dashboard;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage(DashboardViewModel viewModel)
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

    private async void OnExpedientesClicked(
    object sender,
    TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ExpedientesPage));
    }
}
