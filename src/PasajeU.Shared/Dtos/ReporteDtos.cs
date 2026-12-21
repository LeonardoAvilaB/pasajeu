namespace PasajeU.Shared.Dtos;

public record ConteoDto(string Etiqueta, int Cantidad);

public record EstadoUniversidadDto(string Universidad, bool Disponible, int? TiempoRespuestaMs, string? Error);

public record ResumenDto(
    int TotalCarnets,
    int CarnetsActivos,
    int SolicitudesPendientes,
    int ValidacionesHoy,
    int RechazosHoy,
    int ValidadoresActivos,
    List<ConteoDto> CarnetsPorEstado,
    List<ConteoDto> CarnetsPorUniversidad,
    List<ConteoDto> ValidacionesPorDia,
    List<ConteoDto> RechazosPorMotivo,
    List<ConteoDto> ValidacionesPorLinea);

public record ResultadoRevalidacionDto(int Revisados, int Suspendidos, int Reactivados, int Vencidos, int AvisosPorVencer, int SinRespuesta, DateTime Fecha);
