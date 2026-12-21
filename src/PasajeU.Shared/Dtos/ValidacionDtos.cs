namespace PasajeU.Shared.Dtos;

public record ValidarQrDto(string Token);

public record ResultadoValidacionDto(
    bool Valido,
    string Mensaje,
    string? Motivo,
    string? NombreCompleto,
    string? Universidad,
    string? Carrera,
    string? NumeroCarnet,
    string? Foto,
    DateTime? VenceEn,
    int? UsosHoy,
    int? LimiteDiario,
    bool VerificadoEnLinea,
    List<string> Advertencias,
    DateTime Fecha);

public record ValidacionDto(
    Guid Id,
    DateTime Fecha,
    bool Valido,
    string Motivo,
    string? NumeroCarnet,
    string? NombreEstudiante,
    string? Universidad,
    string Validador,
    string? Linea,
    bool VerificadoEnLinea);
