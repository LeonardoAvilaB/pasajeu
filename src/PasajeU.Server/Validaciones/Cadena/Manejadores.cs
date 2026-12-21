using Microsoft.EntityFrameworkCore;
using PasajeU.Server.Carnets;
using PasajeU.Server.Comun;
using PasajeU.Server.Configuracion;
using PasajeU.Server.Datos;
using PasajeU.Server.UniConnect;
using PasajeU.Shared.Enums;
using PasajeU.Server.Validaciones;

namespace PasajeU.Server.Validaciones.Cadena;

public class FirmaQrManejador(ServicioQr qr) : ManejadorValidacion
{
    protected override Task ProcesarAsync(ContextoValidacion contexto, CancellationToken ct)
    {
        contexto.DatosToken = qr.Leer(contexto.Token);
        if (contexto.DatosToken is null)
        {
            contexto.Rechazar(MotivosValidacion.QrInvalido, "El código no es un carnet PasajeU o fue alterado");
        }
        return Task.CompletedTask;
    }
}

public class QrVigenteManejador : ManejadorValidacion
{
    protected override Task ProcesarAsync(ContextoValidacion contexto, CancellationToken ct)
    {
        if (contexto.DatosToken!.ExpiraEn < contexto.Ahora)
        {
            contexto.Rechazar(MotivosValidacion.QrExpirado, "El QR expiró. Pide al estudiante que abra su carnet para actualizarlo");
        }
        return Task.CompletedTask;
    }
}

public class CarnetExistenteManejador(PasajeUDbContext db) : ManejadorValidacion
{
    protected override async Task ProcesarAsync(ContextoValidacion contexto, CancellationToken ct)
    {
        var carnet = await db.Carnets
            .Include(c => c.Estudiante)
            .Include(c => c.Historial)
            .FirstOrDefaultAsync(c => c.Id == contexto.DatosToken!.CarnetId, ct);

        if (carnet is null)
        {
            contexto.Rechazar(MotivosValidacion.CarnetNoEncontrado, "El carnet no existe en PasajeU");
            return;
        }

        contexto.Carnet = carnet;
        if (carnet.VersionQr != contexto.DatosToken!.Version)
        {
            contexto.Rechazar(MotivosValidacion.QrReemplazado, "Este QR fue reemplazado por uno más reciente");
        }
    }
}

public class VigenciaCarnetManejador(MaquinaEstadosCarnet maquina) : ManejadorValidacion
{
    protected override Task ProcesarAsync(ContextoValidacion contexto, CancellationToken ct)
    {
        var carnet = contexto.Carnet!;
        if (carnet.Estado == EstadoCarnet.ACTIVO && carnet.VenceEn is not null && carnet.VenceEn <= contexto.Ahora)
        {
            contexto.Eventos.Add(maquina.Vencer(carnet, "Sistema"));
            contexto.Rechazar(MotivosValidacion.CarnetVencido, "El carnet venció. El estudiante debe solicitar uno nuevo");
        }
        return Task.CompletedTask;
    }
}

public class EstadoCarnetManejador : ManejadorValidacion
{
    protected override Task ProcesarAsync(ContextoValidacion contexto, CancellationToken ct)
    {
        var carnet = contexto.Carnet!;
        if (carnet.EstadoActual.PermiteValidar)
        {
            return Task.CompletedTask;
        }

        var (motivo, mensaje) = carnet.Estado switch
        {
            EstadoCarnet.SUSPENDIDO => (MotivosValidacion.CarnetSuspendido, $"Carnet suspendido: {carnet.Motivo}"),
            EstadoCarnet.VENCIDO => (MotivosValidacion.CarnetVencido, "El carnet está vencido"),
            _ => (MotivosValidacion.CarnetNoActivo, $"El carnet está {carnet.Estado}")
        };
        contexto.Rechazar(motivo, mensaje);
        return Task.CompletedTask;
    }
}

public class InscripcionActivaManejador(IServicioAcademico academico, MaquinaEstadosCarnet maquina) : ManejadorValidacion
{
    private static readonly TimeSpan ToleranciaSinConexion = TimeSpan.FromHours(24);

    protected override async Task ProcesarAsync(ContextoValidacion contexto, CancellationToken ct)
    {
        var carnet = contexto.Carnet!;
        var estudiante = carnet.Estudiante;
        InfoAcademica? info;

        try
        {
            info = await academico.ConsultarAsync(estudiante.Universidad, estudiante.CodRegistro, ct);
        }
        catch (UniConnectNoDisponibleException)
        {
            contexto.VerificadoEnLinea = false;
            var reciente = estudiante.UltimaVerificacion is not null &&
                           contexto.Ahora - estudiante.UltimaVerificacion.Value <= ToleranciaSinConexion;

            if (reciente && estudiante.EstadoAcademico == "ACTIVO")
            {
                contexto.Advertencias.Add($"UniConnect no responde. Se usó la última verificación ({Tiempo.ALocal(estudiante.UltimaVerificacion!.Value):dd/MM HH:mm})");
                return;
            }

            contexto.Rechazar(MotivosValidacion.SinVerificacion, "No se pudo verificar la inscripción en UniConnect y no hay una verificación reciente");
            return;
        }

        if (info is null)
        {
            contexto.Rechazar(MotivosValidacion.InscripcionNoEncontrada, "UniConnect ya no encuentra el registro académico del estudiante");
            return;
        }

        contexto.Academico = info;
        estudiante.ActualizarDesde(info);

        if (info.Origen == OrigenDato.ULTIMO_CONOCIDO)
        {
            contexto.VerificadoEnLinea = false;
            contexto.Advertencias.Add("UniConnect no responde. Se usó el último dato conocido");
        }
        else if (info.Origen == OrigenDato.CACHE)
        {
            contexto.Advertencias.Add($"Verificado en UniConnect a las {Tiempo.ALocal(info.ConsultadoEn):HH:mm} (caché)");
        }

        if (!info.Activo)
        {
            contexto.Eventos.Add(maquina.Suspender(carnet, $"UniConnect reporta al estudiante como {info.Estado}", "Sistema", automatica: true));
            contexto.Rechazar(MotivosValidacion.InscripcionInactiva, $"UniConnect reporta al estudiante como {info.Estado}. El carnet fue suspendido");
        }
    }
}

public class LimiteUsosManejador(PasajeUDbContext db, OpcionesPasajeU opciones) : ManejadorValidacion
{
    protected override async Task ProcesarAsync(ContextoValidacion contexto, CancellationToken ct)
    {
        var inicio = Tiempo.InicioDelDiaUtc(contexto.Ahora);
        var usos = await db.Validaciones.CountAsync(v => v.CarnetId == contexto.Carnet!.Id && v.Valido && v.Fecha >= inicio, ct);

        if (usos >= opciones.LimiteUsosDiarios)
        {
            contexto.UsosHoy = usos;
            contexto.Rechazar(MotivosValidacion.LimiteDiario, $"El carnet ya se usó {usos} veces hoy (límite {opciones.LimiteUsosDiarios})");
            return;
        }
        contexto.UsosHoy = usos + 1;
    }
}
