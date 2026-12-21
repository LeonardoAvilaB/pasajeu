using System.Text.Json.Serialization;

namespace PasajeU.Shared.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<Rol>))]
public enum Rol
{
    ESTUDIANTE,
    VALIDADOR,
    ADMIN
}

[JsonConverter(typeof(JsonStringEnumConverter<EstadoCarnet>))]
public enum EstadoCarnet
{
    SOLICITADO,
    ACTIVO,
    SUSPENDIDO,
    VENCIDO,
    RECHAZADO
}

[JsonConverter(typeof(JsonStringEnumConverter<TipoNotificacion>))]
public enum TipoNotificacion
{
    CARNET_SOLICITADO,
    CARNET_APROBADO,
    CARNET_RECHAZADO,
    CARNET_SUSPENDIDO,
    CARNET_REACTIVADO,
    CARNET_VENCIDO,
    CARNET_POR_VENCER
}
