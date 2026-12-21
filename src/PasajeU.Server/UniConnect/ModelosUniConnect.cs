namespace PasajeU.Server.UniConnect;

public record AcademicRecord(
    string CodRegistro,
    string Universidad,
    string NombreCompleto,
    string Carrera,
    int Semestre,
    int? AnioAcademico,
    decimal Promedio,
    string Documento,
    string Email,
    string Estado,
    string? FechaIngreso);

public record FuenteUniConnect(string Universidad, bool Disponible, string? Error);

public record BusquedaDocumento(string Documento, int Total, List<FuenteUniConnect> Fuentes, List<AcademicRecord> Datos);

public record EstadoUniversidad(string Universidad, bool Disponible, int? TiempoRespuestaMs, string? Error);

public record RespuestaLogin(string AccessToken, int ExpiresIn);
