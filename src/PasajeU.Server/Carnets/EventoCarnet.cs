using PasajeU.Shared.Enums;

namespace PasajeU.Server.Carnets;

public record EventoCarnet(
    Guid CarnetId,
    string Numero,
    Guid UsuarioId,
    string NombreEstudiante,
    string Email,
    TipoNotificacion Tipo,
    EstadoCarnet? De,
    EstadoCarnet A,
    string? Motivo,
    DateTime? VenceEn,
    DateTime Fecha);
