using ExpedienT.Mobile.Models.Expedientes;
using ExpedienT.Mobile.Services.Expedientes;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ExpedienT.Mobile.ViewModels.Expedientes;

public class EditarExpedienteViewModel : INotifyPropertyChanged
{
    private readonly ExpedienteService _expedienteService;

    private int _idExpediente;

    private string _codigo = string.Empty;
    private string _nombre = string.Empty;
    private string _identificacion = string.Empty;
    private string _correo = string.Empty;
    private string _telefono = string.Empty;
    private string _departamento = string.Empty;
    private string _cargo = string.Empty;

    private DateTime _fechaIngresoSeleccionada = DateTime.Today;

    private bool _isBusy;
    private string _mensajeError = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;
    public event Action? ActualizacionCompletada;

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

            ((Command)GuardarCommand).ChangeCanExecute();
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

    public bool HayError =>
        !string.IsNullOrWhiteSpace(MensajeError);

    public ICommand GuardarCommand { get; }
    public ICommand CancelarCommand { get; }

    public EditarExpedienteViewModel(
        ExpedienteService expedienteService)
    {
        _expedienteService = expedienteService;

        GuardarCommand = new Command(
            async () => await GuardarAsync(),
            () => !IsBusy);

        CancelarCommand = new Command(
            async () => await Shell.Current.GoToAsync(".."));
    }

    public void CargarExpediente(ExpedienteDto expediente)
    {
        _idExpediente = expediente.IdExpediente;

        Codigo = expediente.Codigo;
        Nombre = expediente.Nombre;
        Identificacion = expediente.Identificacion;
        Correo = expediente.Correo ?? string.Empty;
        Telefono = expediente.Telefono ?? string.Empty;
        Departamento = expediente.Departamento;
        Cargo = expediente.Cargo;

        FechaIngresoSeleccionada =
            expediente.FechaIngreso ?? DateTime.Today;
    }

    private async Task GuardarAsync()
    {
        if (IsBusy)
            return;

        MensajeError = string.Empty;

        if (!ValidarFormulario())
            return;

        if (_idExpediente <= 0)
        {
            MensajeError =
                "No se encontró un expediente válido para actualizar.";
            return;
        }

        try
        {
            IsBusy = true;

            var expediente = new ActualizarExpedienteDto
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

            await _expedienteService.ActualizarExpedienteAsync(
                _idExpediente,
                expediente);

            ActualizacionCompletada?.Invoke();
        }
        catch (UnauthorizedAccessException ex)
        {
            MensajeError = ex.Message;
        }
        catch (KeyNotFoundException ex)
        {
            MensajeError = ex.Message;
        }
        catch (ArgumentException ex)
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
                "Ocurrió un error inesperado al actualizar el expediente.";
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

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
