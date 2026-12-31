using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ExpedienT.Mobile.Models.Autenticacion;
using ExpedienT.Mobile.Services.Autenticacion;

namespace ExpedienT.Mobile.ViewModels.Autenticacion;

public class LoginViewModel : INotifyPropertyChanged
{
    private readonly AuthService _authService;

    private string _correo = string.Empty;
    private string _contrasena = string.Empty;
    private string _mensajeError = string.Empty;
    private bool _recordarSesion;
    private bool _mostrarContrasena;
    private bool _isBusy;
    public string TextoMostrarContrasena => MostrarContrasena ? "Ocultar" : "Mostrar";
    public bool PuedeIniciarSesion => !IsBusy;

    public event PropertyChangedEventHandler? PropertyChanged;

    public event Action<LoginResponseDto>? LoginExitoso;

    public string Correo
    {
        get => _correo;
        set
        {
            _correo = value;
            OnPropertyChanged();
        }
    }

    public string Contrasena
    {
        get => _contrasena;
        set
        {
            _contrasena = value;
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

    public bool HayError => !string.IsNullOrWhiteSpace(MensajeError);

    public bool RecordarSesion
    {
        get => _recordarSesion;
        set
        {
            _recordarSesion = value;
            OnPropertyChanged();
        }
    }

    public bool MostrarContrasena
    {
        get => _mostrarContrasena;
        set
        {
            _mostrarContrasena = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(OcultarContrasena));
            OnPropertyChanged(nameof(TextoMostrarContrasena));
        }
    }

    public bool OcultarContrasena => !MostrarContrasena;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            _isBusy = value;
            OnPropertyChanged();
            ((Command)IniciarSesionCommand).ChangeCanExecute();
            OnPropertyChanged(nameof(PuedeIniciarSesion));
        }
    }

    public ICommand IniciarSesionCommand { get; }

    public ICommand MostrarContrasenaCommand { get; }

    public LoginViewModel(AuthService authService)
    {
        _authService = authService;

        IniciarSesionCommand = new Command(
            async () => await IniciarSesionAsync(),
            () => !IsBusy);

        MostrarContrasenaCommand = new Command(
            () => MostrarContrasena = !MostrarContrasena);
    }

    private async Task IniciarSesionAsync()
    {
        MensajeError = string.Empty;

        if (string.IsNullOrWhiteSpace(Correo))
        {
            MensajeError = "Ingrese su correo electrónico.";
            return;
        }

        if (!EsCorreoValido(Correo))
        {
            MensajeError = "Ingrese un correo electrónico válido.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Contrasena))
        {
            MensajeError = "Ingrese su contraseña.";
            return;
        }

        try
        {
            IsBusy = true;

            var respuesta = await _authService.IniciarSesionAsync(Correo, Contrasena);

            LoginExitoso?.Invoke(respuesta);
        }
        catch (HttpRequestException ex)
        {
            MensajeError = ex.Message;
        }
        catch (TaskCanceledException)
        {
            MensajeError = "No se pudo conectar con el servidor.";
        }
        catch (Exception)
        {
            MensajeError = "Ocurrió un error al intentar iniciar sesión.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static bool EsCorreoValido(string correo)
    {
        try
        {
            var direccion = new System.Net.Mail.MailAddress(correo);
            return direccion.Address == correo.Trim();
        }
        catch
        {
            return false;
        }
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? nombre = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
    }
}
