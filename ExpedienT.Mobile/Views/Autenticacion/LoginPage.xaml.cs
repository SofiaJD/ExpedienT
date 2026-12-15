
using ExpedienT.Mobile.Models.Autenticacion;
using ExpedienT.Mobile.ViewModels.Autenticacion;
using ExpedienT.Mobile.Views.Dashboard;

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

    private async void OnLoginExitoso(LoginResponseDto respuesta)
    {
        await Shell.Current.GoToAsync(
            nameof(DashboardPage));
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _viewModel.LoginExitoso -= OnLoginExitoso;
    }
}
