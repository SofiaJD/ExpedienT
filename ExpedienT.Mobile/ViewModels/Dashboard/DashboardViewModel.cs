using ExpedienT.Mobile.Models.Dashboard;
using ExpedienT.Mobile.Services.Autenticacion;
using ExpedienT.Mobile.Services.Dashboard;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace ExpedienT.Mobile.ViewModels.Dashboard;

public class DashboardViewModel : INotifyPropertyChanged
{
    private readonly DashboardService _dashboardService;
    private readonly AuthService _authService;

    private int _expedientesActivos;
    private int _expedientesEsteMes;
    private int _documentosTotales;
    private int _expedientesPendientes;
    private int _documentosPorVencer;
    private bool _isBusy;
    private string _mensajeError = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public int ExpedientesActivos
    {
        get => _expedientesActivos;
        set => SetProperty(ref _expedientesActivos, value);
    }

    public int ExpedientesEsteMes
    {
        get => _expedientesEsteMes;
        set => SetProperty(ref _expedientesEsteMes, value);
    }

    public int DocumentosTotales
    {
        get => _documentosTotales;
        set => SetProperty(ref _documentosTotales, value);
    }

    public int ExpedientesPendientes
    {
        get => _expedientesPendientes;
        set => SetProperty(ref _expedientesPendientes, value);
    }

    public int DocumentosPorVencer
    {
        get => _documentosPorVencer;
        set => SetProperty(ref _documentosPorVencer, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public string MensajeError
    {
        get => _mensajeError;
        set
        {
            if (SetProperty(ref _mensajeError, value))
                OnPropertyChanged(nameof(HayError));
        }
    }

    public bool HayError => !string.IsNullOrWhiteSpace(MensajeError);

    public string NombreUsuario =>
        _authService.SesionActual?.Nombre ?? "Usuario";

    public string InicialesUsuario
    {
        get
        {
            var partes = NombreUsuario
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (partes.Length == 0)
                return "U";

            if (partes.Length == 1)
                return partes[0][0].ToString().ToUpperInvariant();

            return $"{partes[0][0]}{partes[^1][0]}"
                .ToUpperInvariant();
        }
    }

    public string FechaActual =>
        DateTime.Now.ToString(
            "dddd, d 'de' MMMM",
            new CultureInfo("es-DO"));

    public ObservableCollection<ActividadRecienteDto> ActividadesRecientes
    { get; } = new();

    public DashboardViewModel(
        DashboardService dashboardService,
        AuthService authService)
    {
        _dashboardService = dashboardService;
        _authService = authService;
    }

    public async Task CargarAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            MensajeError = string.Empty;

            var dashboard = await _dashboardService.ObtenerDashboardAsync();

            ExpedientesActivos = dashboard.ExpedientesActivos;
            ExpedientesEsteMes = dashboard.ExpedientesEsteMes;
            DocumentosTotales = dashboard.DocumentosTotales;
            ExpedientesPendientes = dashboard.ExpedientesPendientes;
            DocumentosPorVencer = dashboard.DocumentosPorVencer;

            ActividadesRecientes.Clear();

            foreach (var actividad in dashboard.ActividadesRecientes)
            {
                ActividadesRecientes.Add(actividad);
            }

            OnPropertyChanged(nameof(NombreUsuario));
            OnPropertyChanged(nameof(InicialesUsuario));
            OnPropertyChanged(nameof(FechaActual));
        }
        catch (UnauthorizedAccessException ex)
        {
            await Shell.Current.DisplayAlert(
                "Problema de autenticación",
                ex.Message,
                "Aceptar");

            _authService.CerrarSesion();

            await Shell.Current.GoToAsync("//splash");
        }
        catch (HttpRequestException)
        {
            MensajeError = "No fue posible cargar la información. Intente nuevamente.";
        }
        catch (Exception)
        {
            MensajeError = "Ocurrió un error al cargar el Dashboard.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(backingStore, value))
            return false;

        backingStore = value;
        OnPropertyChanged(propertyName);

        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
