
namespace ExpedienT.Mobile.Views.Autenticacion;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();
    }

    private async void OnComenzarClicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(LoginPage));
    }
}

