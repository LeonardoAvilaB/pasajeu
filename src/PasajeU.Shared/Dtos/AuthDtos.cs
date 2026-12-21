using PasajeU.Shared.Enums;

namespace PasajeU.Shared.Dtos;

public record LoginDto(string Email, string Password);

public record UsuarioDto(Guid Id, string Nombre, string Email, Rol Rol, string? Linea);

public record SesionDto(string AccessToken, int ExpiresIn, UsuarioDto Usuario);

public record IniciarRegistroDto(string Documento);

public record OpcionRegistroDto(string Universidad, string Carrera, int Semestre, string EmailEnmascarado);

public record OpcionesRegistroDto(string Documento, string NombreCompleto, List<OpcionRegistroDto> Opciones);

public record SolicitarCodigoDto(string Documento, string Universidad);

public record CodigoEnviadoDto(string EmailEnmascarado, int ExpiraEnMinutos);

public record ConfirmarRegistroDto(string Documento, string Universidad, string Codigo, string Password);

public record CrearValidadorDto(string Nombre, string Email, string Password, string Linea);

public record ValidadorDto(Guid Id, string Nombre, string Email, string Linea, bool Activo, int ValidacionesHoy, DateTime CreadoEn);

public record MensajeDto(string Message);
