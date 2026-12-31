using ExpedienT.Mobile.Models.Expedientes;
using ExpedienT.Mobile.Services.Expedientes;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ExpedienT.Mobile.ViewModels.Expedientes;

public class DetalleExpedienteViewModel : INotifyPropertyChanged
{
    private readonly ExpedienteService _expedienteService;

    private ExpedienteDto? _expediente;
    private bool _isBusy;
    private string _mensajeError = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ExpedienteDto? Expediente
    {
        get => _expediente;
        set
        {
            _expediente = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HayExpediente));
        }
    }

    public bool HayExpediente => Expediente is not null;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            _isBusy = value;
            OnPropertyChanged();
        }
    }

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

    public DetalleExpedienteViewModel(
        ExpedienteService expedienteService)
    {
        _expedienteService = expedienteService;
    }

    public async Task CargarAsync(int idExpediente)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            MensajeError = string.Empty;
            Expediente = null;

            Expediente = await _expedienteService
                .ObtenerExpedientePorIdAsync(idExpediente);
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
        catch (HttpRequestException)
        {
            MensajeError =
                "No fue posible obtener la información del expediente. Intenta nuevamente.";
        }
        catch (Exception)
        {
            MensajeError =
                "Ocurrió un error inesperado al consultar el expediente.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
