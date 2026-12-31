namespace ExpedienT.Mobile.Services;

public class DispositivoService
{
    // 1. Funcionalidad móvil: Tomar foto con la cámara para adjuntar documentos
    public async Task<FileResult?> TomarFotoDocumentoAsync()
    {
        if (!MediaPicker.Default.IsCaptureSupported)
            throw new NotSupportedException("Este dispositivo no soporta captura con cámara.");

        var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
                throw new PermissionException("Se requiere permiso de cámara para capturar documentos.");
        }

        return await MediaPicker.Default.CapturePhotoAsync(new MediaPickerOptions
        {
            Title = $"Documento_{DateTime.Now:yyyyMMdd_HHmmss}.jpg"
        });
    }

    // 2. Funcionalidad móvil: Obtener ubicación GPS actual del usuario
    public async Task<string> ObtenerUbicacionActualAsync()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
                throw new PermissionException("Se requiere permiso de ubicación para registrar el lugar.");
        }

        var solicitud = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
        var ubicacion = await Geolocation.Default.GetLocationAsync(solicitud);

        if (ubicacion is null)
            return "Ubicación no disponible";

        return $"Lat: {ubicacion.Latitude:F5}, Lon: {ubicacion.Longitude:F5}";
    }

    // 3. Mejora de UX: Vibración suave al completar una acción importante
    public void NotificarVibracionExito()
    {
        try
        {
            if (HapticFeedback.Default.IsSupported)
                HapticFeedback.Default.Perform(HapticFeedbackType.Click);
        }
        catch { }
    }
}
