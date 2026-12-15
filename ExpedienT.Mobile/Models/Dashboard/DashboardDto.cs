namespace ExpedienT.Mobile.Models.Dashboard;

public class DashboardDto
{
    public int ExpedientesActivos { get; set; }
    public int ExpedientesEsteMes { get; set; }
    public int DocumentosTotales { get; set; }
    public int ExpedientesPendientes { get; set; }
    public int DocumentosPorVencer { get; set; }

    public IEnumerable<ActividadRecienteDto> ActividadesRecientes { get; set; }
        = Enumerable.Empty<ActividadRecienteDto>();
}
