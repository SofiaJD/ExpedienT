using ExpedienT.Mobile.ViewModels.Dashboard;
using ExpedienT.Mobile.Views.Expedientes;
using ExpedienT.Mobile.Views.Categorias;
using ExpedienT.Mobile.Views.Usuarios;
using ExpedienT.Mobile.Views.Perfil;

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

    // Acceso al listado de expedientes
    private async void OnExpedientesClicked(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(
            "//expedientes");
    }

    // Acceso rápido para crear un nuevo expediente
    private async void OnNuevoClicked(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(CrearExpedientePage));
    }

    // Acceso rápido para cargar documentos
    private async void OnCargarClicked(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(
            "//expedientes",
            new ShellNavigationQueryParameters
            {
                { "ModoCarga", true },
                { "ModoDocumentos", false }
            });
    }

    // Acceso rápido para gestionar categorías
    private async void OnCategoriasClicked(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(CategoriasPage));
    }

    // Acceso rápido para gestionar usuarios
    private async void OnUsuariosClicked(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(UsuariosPage));
    }

    // Acceso directo al perfil mediante las iniciales
    private async void OnAbrirPerfilClicked(
        object sender,
        EventArgs e)
    {
        if (sender is not Button boton || !boton.IsEnabled)
            return;

        try
        {
            boton.IsEnabled = false;

            await Shell.Current.GoToAsync(
                nameof(PerfilPage));
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Error",
                "No fue posible acceder al perfil.",
                "Aceptar");
        }
        finally
        {
            boton.IsEnabled = true;
        }
    }
}