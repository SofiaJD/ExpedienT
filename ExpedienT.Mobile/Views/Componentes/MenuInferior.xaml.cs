using ExpedienT.Mobile.Views.Dashboard;
using ExpedienT.Mobile.Views.Expedientes;

namespace ExpedienT.Mobile.Views.Componentes;

public partial class MenuInferior : ContentView
{
    public MenuInferior()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty PaginaActivaProperty =
        BindableProperty.Create(
            nameof(PaginaActiva),
            typeof(string),
            typeof(MenuInferior),
            string.Empty,
            propertyChanged: OnPaginaActivaChanged);

    public string PaginaActiva
    {
        get => (string)GetValue(PaginaActivaProperty);
        set => SetValue(PaginaActivaProperty, value);
    }

    private static void OnPaginaActivaChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is MenuInferior menu)
            menu.ActualizarSeleccion();
    }

    private void ActualizarSeleccion()
    {
        var azul = (Color)Application.Current!.Resources["Azul"];
        var secundario = (Color)Application.Current.Resources["TextoSecundario"];

        bool inicioActivo = PaginaActiva == "Inicio";
        bool expedientesActivo = PaginaActiva == "Expedientes";
        bool documentosActivo = PaginaActiva == "Documentos";

        IconoInicio.Stroke = inicioActivo ? azul : secundario;
        TextoInicio.TextColor = inicioActivo ? azul : secundario;

        IconoExpedientes.Stroke = expedientesActivo ? azul : secundario;
        TextoExpedientes.TextColor = expedientesActivo ? azul : secundario;

        // Los elementos de documentos se identificarán mediante su posición.
        var opcionDocumentos = (VerticalStackLayout)((Grid)Content).Children[2];
        var iconoDocumentos = (Microsoft.Maui.Controls.Shapes.Path)opcionDocumentos.Children[0];

        var textoDocumentos = (Label)opcionDocumentos.Children[1];

        iconoDocumentos.Stroke = documentosActivo ? azul : secundario;
        textoDocumentos.TextColor = documentosActivo ? azul : secundario;
    }

    private async void OnInicioClicked(object sender, TappedEventArgs e)
    {
        if (PaginaActiva == "Inicio")
            return;

        await Shell.Current.GoToAsync("//inicio");
    }

    private async void OnExpedientesClicked(object sender, TappedEventArgs e)
    {
        if (PaginaActiva == "Expedientes")
            return;

        await Shell.Current.GoToAsync("//expedientes");
    }
}
