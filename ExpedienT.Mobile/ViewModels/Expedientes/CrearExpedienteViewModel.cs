using ExpedienT.Mobile.Models.Expedientes;
using ExpedienT.Mobile.Services.Expedientes;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ExpedienT.Mobile.ViewModels.Expedientes;

public class CrearExpedienteViewModel : INotifyPropertyChanged
{
    private readonly ExpedienteService _expedienteService;

    private string _codigo = string.Empty;
    private string _nombre = string.Empty;
    private string _identificacion = string.Empty;
    private string _departamento = string.Empty;
    private string _cargo = string.Empty;
    private string _correo = string.Empty;
    private string _telefono = string.Empty;
    private DateTime _fechaIngresoSeleccionada = DateTime.Today;

    private bool _isBusy;
    private string _mensajeError = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;
    public event Action? RegistroCompletado;

    public string Codigo
    {
        get => _codigo;
        set
        {
            _codigo = value;
            OnPropertyChanged();
        }
    }

    public string Nombre
    {
        get => _nombre;
        set
        {
            _nombre = value;
            OnPropertyChanged();
        }
    }

    public string Identificacion
    {
        get => _identificacion;
        set
        {
            _identificacion = value;
            OnPropertyChanged();
        }
    }

    public string Departamento
    {
        get => _departamento;
        set
        {
            _departamento = value;
            OnPropertyChanged();
        }
    }

    public string Cargo
    {
        get => _cargo;
        set
        {
            _cargo = value;
            OnPropertyChanged();
        }
    }

    public string Correo
    {
        get => _correo;
        set
        {
            _correo = value;
            OnPropertyChanged();
        }
    }

    public string Telefono
    {
        get => _telefono;
        set
        {
            _telefono = value;
            OnPropertyChanged();
        }
    }

    public DateTime FechaIngresoSeleccionada
    {
        get => _fechaIngresoSeleccionada;
        set
        {
            _fechaIngresoSeleccionada = value;
            OnPropertyChanged();
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            _isBusy = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(NoEstaOcupado));
            ((Command)RegistrarCommand).ChangeCanExecute();
        }
    }

    public bool NoEstaOcupado => !IsBusy;

    public string MensajeError
    {
        get => _mensajeError;
        set
        {
            _mensajeError = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HayError));
        }
    }

    public bool HayError => !string.IsNullOrWhiteSpace(MensajeError);

    public ICommand RegistrarCommand { get; }
    public ICommand CancelarCommand { get; }

    public CrearExpedienteViewModel(
        ExpedienteService expedienteService)
    {
        _expedienteService = expedienteService;

        RegistrarCommand = new Command(
            async () => await RegistrarAsync(),
            () => !IsBusy);

        CancelarCommand = new Command(
            async () => await Shell.Current.GoToAsync(".."));
    }

    private async Task RegistrarAsync()
    {
        if (IsBusy)
            return;

        MensajeError = string.Empty;

        if (!ValidarFormulario())
            return;

        try
        {
            IsBusy = true;

            var expediente = new CrearExpedienteDto
            {
                Codigo = Codigo.Trim(),
                Nombre = Nombre.Trim(),
                Identificacion = Identificacion.Trim(),
                Correo = string.IsNullOrWhiteSpace(Correo)
                    ? null
                    : Correo.Trim(),
                Telefono = string.IsNullOrWhiteSpace(Telefono)
                    ? null
                    : Telefono.Trim(),
                Departamento = Departamento.Trim(),
                Cargo = Cargo.Trim(),
                FechaIngreso = FechaIngresoSeleccionada
            };

            await _expedienteService.RegistrarExpedienteAsync(
                expediente);

            LimpiarFormulario();

            RegistroCompletado?.Invoke();
        }
        catch (UnauthorizedAccessException ex)
        {
            MensajeError = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            MensajeError = ex.Message;
        }
        catch (HttpRequestException ex)
        {
            MensajeError = ex.Message;
        }
        catch (Exception)
        {
            MensajeError =
                "Ocurrió un error inesperado al registrar el expediente.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool ValidarFormulario()
    {
        if (string.IsNullOrWhiteSpace(Codigo))
        {
            MensajeError = "El código del expediente es obligatorio.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Nombre))
        {
            MensajeError = "El nombre del empleado es obligatorio.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Identificacion))
        {
            MensajeError = "La identificación es obligatoria.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Departamento))
        {
            MensajeError = "El departamento es obligatorio.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Cargo))
        {
            MensajeError = "El cargo es obligatorio.";
            return false;
        }

        return true;
    }

    private void LimpiarFormulario()
    {
        Codigo = string.Empty;
        Nombre = string.Empty;
        Identificacion = string.Empty;
        Correo = string.Empty;
        Telefono = string.Empty;
        Departamento = string.Empty;
        Cargo = string.Empty;
        FechaIngresoSeleccionada = DateTime.Today;
        MensajeError = string.Empty;
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
