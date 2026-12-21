using PasajeU.Shared.Enums;

namespace PasajeU.Shared.Dtos;

public record SolicitarCarnetDto(string FotoBase64, string FotoTipo);

public record MotivoDto(string Motivo);

public record HistorialCarnetDto(EstadoCarnet? De, EstadoCarnet A, string Motivo, string Actor, DateTime Fecha);

public record CarnetDto(
    Guid Id,
    string Numero,
    EstadoCarnet Estado,
    string? Motivo,
    string NombreCompleto,
    string Documento,
    string Universidad,
    string CodRegistro,
    string Carrera,
    int Semestre,
    string? EstadoAcademico,
    DateTime? UltimaVerificacion,
    DateTime SolicitadoEn,
    DateTime? EmitidoEn,
    DateTime? VenceEn,
    string? Foto,
    int ValidacionesHoy,
    List<HistorialCarnetDto> Historial);

public record CarnetResumenDto(
    Guid Id,
    string Numero,
    EstadoCarnet Estado,
    string NombreCompleto,
    string Documento,
    string Universidad,
    string Carrera,
    DateTime SolicitadoEn,
    DateTime? VenceEn,
    string? Motivo);

public record QrCarnetDto(string Token, string ImagenPng, DateTime ExpiraEn, int SegundosVigencia);

public record PaginaDto<T>(List<T> Datos, int Total, int Pagina, int TamanoPagina);
