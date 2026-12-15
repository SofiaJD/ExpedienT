namespace ExpedienT.Mobile.Views.Autenticacion;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();
    }

    private async void OnComenzarClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Expedien-T",
            "La pantalla de inicio de sesión se implementará a continuación.",
            "Aceptar");
    }
}
