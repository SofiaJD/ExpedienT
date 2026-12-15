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
                Departamento = Departamento.Trim(),
                Cargo = Cargo.Trim()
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
        Departamento = string.Empty;
        Cargo = string.Empty;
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
