using System.Globalization;
using PasajeU.Server.Carnets;
using PasajeU.Server.Comun;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Notificaciones;

public static class MensajesCarnet
{
    private static readonly CultureInfo Cultura = new("es-BO");

    public static (string Titulo, string Mensaje) Para(EventoCarnet e)
    {
        var vence = e.VenceEn is null ? "" : Tiempo.ALocal(e.VenceEn.Value).ToString("dd 'de' MMMM 'de' yyyy", Cultura);

        return e.Tipo switch
        {
            TipoNotificacion.CARNET_SOLICITADO => ("Solicitud recibida",
                $"Recibimos tu solicitud de carnet {e.Numero}. La Secretaría de Movilidad la revisará pronto."),
            TipoNotificacion.CARNET_APROBADO => ("¡Tu carnet está activo!",
                $"Tu carnet {e.Numero} fue aprobado y es válido hasta el {vence}. Ya puedes mostrar tu QR en el micro."),
            TipoNotificacion.CARNET_RECHAZADO => ("Solicitud rechazada",
                $"Tu solicitud {e.Numero} fue rechazada: {e.Motivo}. Puedes enviar una nueva solicitud."),
            TipoNotificacion.CARNET_SUSPENDIDO => ("Carnet suspendido",
                $"Tu carnet {e.Numero} fue suspendido: {e.Motivo}."),
            TipoNotificacion.CARNET_REACTIVADO => ("Carnet reactivado",
                $"Tu carnet {e.Numero} volvió a estar activo. Abre tu carnet para ver el QR nuevo."),
            TipoNotificacion.CARNET_VENCIDO => ("Carnet vencido",
                $"Tu carnet {e.Numero} venció. Solicita uno nuevo para seguir usando el pasaje estudiantil."),
            TipoNotificacion.CARNET_POR_VENCER => ("Tu carnet vence pronto",
                $"Tu carnet {e.Numero} vence el {vence}. Recuerda solicitar uno nuevo cuando venza."),
            _ => ("PasajeU", $"Novedad en tu carnet {e.Numero}.")
        };
    }
}
