using ExpedienT.Mobile.Models.Expedientes;
using ExpedienT.Mobile.Services.Expedientes;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ExpedienT.Mobile.ViewModels.Expedientes;

public class ExpedienteViewModel : INotifyPropertyChanged
{
    private readonly ExpedienteService _expedienteService;

    private bool _isBusy;
    private bool _hayError;
    private string _mensajeError = string.Empty;

    public ObservableCollection<ExpedienteDto> Expedientes { get; } = new();

    public ICommand ActualizarCommand { get; }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (_isBusy != value)
            {
                _isBusy = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(NoEstaOcupado));
            }
        }
    }

    public bool NoEstaOcupado => !IsBusy;

    public bool HayError
    {
        get => _hayError;
        set
        {
            if (_hayError != value)
            {
                _hayError = value;
                OnPropertyChanged();
            }
        }
    }

    public string MensajeError
    {
        get => _mensajeError;
        set
        {
            if (_mensajeError != value)
            {
                _mensajeError = value;
                OnPropertyChanged();
            }
        }
    }

    public bool HayExpedientes => Expedientes.Count > 0;

    public bool ListaVacia => !IsBusy && !HayError && !HayExpedientes;

    public ExpedienteViewModel(ExpedienteService expedienteService)
    {
        _expedienteService = expedienteService;

        ActualizarCommand = new Command(
            async () => await CargarAsync(),
            () => !IsBusy
        );

        Expedientes.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(HayExpedientes));
            OnPropertyChanged(nameof(ListaVacia));
        };
    }

    public async Task CargarAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            HayError = false;
            MensajeError = string.Empty;

            var resultado =
                await _expedienteService.ObtenerExpedientesAsync();

            Expedientes.Clear();

            foreach (var expediente in resultado)
            {
                Expedientes.Add(expediente);
            }
        }
        catch (UnauthorizedAccessException)
        {
            HayError = true;
            MensajeError = "Tu sesión no está disponible o ha expirado. Inicia sesión nuevamente.";
        }
        catch (InvalidOperationException ex)
        {
            HayError = true;
            MensajeError = ex.Message;
        }
        catch (HttpRequestException)
        {
            HayError = true;
            MensajeError = "No fue posible conectar con el servidor. Intenta nuevamente.";
        }
        catch (Exception)
        {
            HayError = true;
            MensajeError = "Ocurrió un error al cargar los expedientes.";
        }
        finally
        {
            IsBusy = false;

            if (ActualizarCommand is Command comando)
                comando.ChangeCanExecute();

            OnPropertyChanged(nameof(ListaVacia));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? nombre = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
    }
}
