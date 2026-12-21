using PasajeU.Shared.Enums;

namespace PasajeU.Shared.Dtos;

public record NotificacionDto(Guid Id, TipoNotificacion Tipo, string Titulo, string Mensaje, bool Leida, DateTime Fecha);
