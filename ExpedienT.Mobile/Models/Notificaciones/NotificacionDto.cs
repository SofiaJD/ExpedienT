using System;
using System.Text.Json.Serialization;

namespace ExpedienT.Mobile.Models.Notificaciones;

public class NotificacionDto
{
    public int IdNotificacion { get; set; }

    public string Mensaje { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }

    public string Estado { get; set; } = string.Empty;

    // Identificar notificaciones pendientes
    [JsonIgnore]
    public bool EsPendiente =>
        string.Equals(
            Estado?.Trim(),
            "No leida",
            StringComparison.OrdinalIgnoreCase);

    // Identificar notificaciones leídas
    [JsonIgnore]
    public bool EsLeida =>
        string.Equals(
            Estado?.Trim(),
            "Leida",
            StringComparison.OrdinalIgnoreCase);

    // Mostrar el estado en la interfaz
    [JsonIgnore]
    public string EstadoTexto =>
        EsPendiente
            ? "No leído"
            : EsLeida
                ? "Leído"
                : "Sin estado";

    // Formato de fecha y hora
    [JsonIgnore]
    public string FechaTexto =>
        Fecha.ToString("dd/MM/yyyy hh:mm tt");
}