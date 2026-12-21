using PasajeU.Server.Configuracion;
using PasajeU.Server.Entidades;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Carnets;

public class MaquinaEstadosCarnet(OpcionesPasajeU opciones)
{
    public EventoCarnet Registrar(Carnet carnet, string actor)
    {
        carnet.Historial.Add(new HistorialCarnet
        {
            CarnetId = carnet.Id,
            De = null,
            A = EstadoCarnet.SOLICITADO,
            Motivo = "Solicitud enviada por el estudiante",
            Actor = actor,
            Fecha = carnet.SolicitadoEn
        });
        return Evento(carnet, TipoNotificacion.CARNET_SOLICITADO, null, "Solicitud recibida");
    }

    public EventoCarnet Aprobar(Carnet carnet, string actor) =>
        Aplicar(carnet, actor, "Aprobado por la Secretaría de Movilidad", TipoNotificacion.CARNET_APROBADO,
            e => e.Aprobar(carnet, DateTime.UtcNow, opciones.CarnetVigenciaMeses));

    public EventoCarnet Rechazar(Carnet carnet, string motivo, string actor) =>
        Aplicar(carnet, actor, motivo, TipoNotificacion.CARNET_RECHAZADO, e => e.Rechazar(carnet, motivo));

    public EventoCarnet Suspender(Carnet carnet, string motivo, string actor, bool automatica = false) =>
        Aplicar(carnet, actor, motivo, TipoNotificacion.CARNET_SUSPENDIDO, e => e.Suspender(carnet, motivo, automatica));

    public EventoCarnet Reactivar(Carnet carnet, string motivo, string actor) =>
        Aplicar(carnet, actor, motivo, TipoNotificacion.CARNET_REACTIVADO, e => e.Reactivar(carnet));

    public EventoCarnet Vencer(Carnet carnet, string actor) =>
        Aplicar(carnet, actor, "Terminó el periodo de vigencia", TipoNotificacion.CARNET_VENCIDO, e => e.Vencer(carnet));

    public EventoCarnet AvisoVencimiento(Carnet carnet)
    {
        carnet.AvisoVencimientoEnviado = true;
        return Evento(carnet, TipoNotificacion.CARNET_POR_VENCER, carnet.Estado, null);
    }

    private static EventoCarnet Aplicar(Carnet carnet, string actor, string motivo, TipoNotificacion tipo, Action<Estados.EstadoCarnetBase> transicion)
    {
        var anterior = carnet.Estado;
        transicion(carnet.EstadoActual);

        carnet.Historial.Add(new HistorialCarnet
        {
            CarnetId = carnet.Id,
            De = anterior,
            A = carnet.Estado,
            Motivo = motivo,
            Actor = actor,
            Fecha = DateTime.UtcNow
        });

        return Evento(carnet, tipo, anterior, motivo);
    }

    private static EventoCarnet Evento(Carnet carnet, TipoNotificacion tipo, EstadoCarnet? de, string? motivo) => new(
        carnet.Id,
        carnet.Numero,
        carnet.Estudiante.UsuarioId,
        carnet.Estudiante.NombreCompleto,
        carnet.Estudiante.EmailInstitucional,
        tipo,
        de,
        carnet.Estado,
        motivo,
        carnet.VenceEn,
        DateTime.UtcNow);
}
