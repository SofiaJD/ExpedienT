using ExpedienT.Mobile.ViewModels.Autenticacion;

namespace ExpedienT.Mobile.Views.Autenticacion;

public partial class LoginPage : ContentPage
{
    private readonly LoginViewModel _viewModel;

    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;

        _viewModel.LoginExitoso += OnLoginExitoso;
    }

    private async void OnLoginExitoso(
        ExpedienT.Mobile.Models.Autenticacion.LoginResponseDto respuesta)
    {
        await DisplayAlert(
            "Inicio de sesión exitoso",
            $"Bienvenido, {respuesta.Nombre}. La autenticación se realizó correctamente.",
            "Continuar");
    }
}
