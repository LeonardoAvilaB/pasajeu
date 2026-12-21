using Microsoft.EntityFrameworkCore;
using PasajeU.Server.Carnets;
using PasajeU.Server.Configuracion;
using PasajeU.Server.Datos;
using PasajeU.Server.Notificaciones;
using PasajeU.Server.UniConnect;
using PasajeU.Shared.Dtos;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Revalidacion;

public class ServicioRevalidacion(
    PasajeUDbContext db,
    MaquinaEstadosCarnet maquina,
    PublicadorEventosCarnet publicador,
    IServicioAcademico academico,
    OpcionesPasajeU opciones,
    EstadoRevalidacion estado,
    ILogger<ServicioRevalidacion> logger)
{
    public async Task<ResultadoRevalidacionDto> EjecutarAsync(CancellationToken ct)
    {
        var ahora = DateTime.UtcNow;
        var eventos = new List<EventoCarnet>();
        int suspendidos = 0, reactivados = 0, vencidos = 0, avisos = 0, sinRespuesta = 0;

        var carnets = await db.Carnets
            .Include(c => c.Estudiante)
            .Include(c => c.Historial)
            .Where(c => c.Estado == EstadoCarnet.ACTIVO || (c.Estado == EstadoCarnet.SUSPENDIDO && c.SuspensionAutomatica))
            .ToListAsync(ct);

        foreach (var carnet in carnets)
        {
            if (carnet.VenceEn is not null && carnet.VenceEn <= ahora)
            {
                eventos.Add(maquina.Vencer(carnet, "Revalidación automática"));
                vencidos++;
                continue;
            }

            InfoAcademica? info;
            try
            {
                academico.Olvidar(carnet.Estudiante.Universidad, carnet.Estudiante.CodRegistro);
                info = await academico.ConsultarAsync(carnet.Estudiante.Universidad, carnet.Estudiante.CodRegistro, ct);
            }
            catch (UniConnectNoDisponibleException)
            {
                sinRespuesta++;
                continue;
            }

            if (info is null || info.Origen == OrigenDato.ULTIMO_CONOCIDO)
            {
                sinRespuesta++;
                continue;
            }

            carnet.Estudiante.ActualizarDesde(info);

            if (carnet.Estado == EstadoCarnet.ACTIVO && !info.Activo)
            {
                eventos.Add(maquina.Suspender(carnet, $"UniConnect reporta al estudiante como {info.Estado}", "Revalidación automática", automatica: true));
                suspendidos++;
                continue;
            }

            if (carnet.Estado == EstadoCarnet.SUSPENDIDO && info.Activo)
            {
                eventos.Add(maquina.Reactivar(carnet, "UniConnect volvió a reportar al estudiante como ACTIVO", "Revalidación automática"));
                reactivados++;
            }

            if (carnet.Estado == EstadoCarnet.ACTIVO && !carnet.AvisoVencimientoEnviado &&
                carnet.VenceEn is not null && carnet.VenceEn <= ahora.AddDays(opciones.AvisoVencimientoDias))
            {
                eventos.Add(maquina.AvisoVencimiento(carnet));
                avisos++;
            }
        }

        await db.SaveChangesAsync(ct);
        await publicador.PublicarAsync(eventos, ct);

        var resultado = new ResultadoRevalidacionDto(carnets.Count, suspendidos, reactivados, vencidos, avisos, sinRespuesta, ahora);
        estado.Ultimo = resultado;
        logger.LogInformation(
            "Revalidación: {Revisados} revisados, {Suspendidos} suspendidos, {Reactivados} reactivados, {Vencidos} vencidos, {Avisos} avisos, {SinRespuesta} sin respuesta",
            resultado.Revisados, suspendidos, reactivados, vencidos, avisos, sinRespuesta);
        return resultado;
    }
}

public class EstadoRevalidacion
{
    public ResultadoRevalidacionDto? Ultimo { get; set; }
}
