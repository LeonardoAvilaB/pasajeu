using Microsoft.EntityFrameworkCore;
using PasajeU.Server.Comun;
using PasajeU.Server.Configuracion;
using PasajeU.Server.Datos;
using PasajeU.Server.Entidades;
using PasajeU.Server.Notificaciones;
using PasajeU.Server.Validaciones.Cadena;
using PasajeU.Shared.Dtos;

namespace PasajeU.Server.Validaciones;

public class ValidacionesService(
    PasajeUDbContext db,
    CadenaValidacion cadena,
    PublicadorEventosCarnet publicador,
    OpcionesPasajeU opciones)
{
    public async Task<ResultadoValidacionDto> ValidarAsync(Guid validadorId, string token, CancellationToken ct)
    {
        var validador = await db.Usuarios.FindAsync([validadorId], ct)
                        ?? throw new NoAutorizadoException("Sesión no válida");

        var contexto = new ContextoValidacion(token ?? "", DateTime.UtcNow);
        await cadena.Construir().ManejarAsync(contexto, ct);

        var valido = !contexto.Rechazado;
        db.Validaciones.Add(new Validacion
        {
            CarnetId = contexto.Carnet?.Id,
            ValidadorId = validador.Id,
            Fecha = contexto.Ahora,
            Valido = valido,
            Motivo = valido ? MotivosValidacion.Valido : contexto.Motivo!,
            Linea = validador.Linea,
            VerificadoEnLinea = contexto.VerificadoEnLinea
        });
        await db.SaveChangesAsync(ct);
        await publicador.PublicarAsync(contexto.Eventos, ct);

        var carnet = contexto.Carnet;
        return new ResultadoValidacionDto(
            valido,
            valido ? "Pasaje estudiantil autorizado" : contexto.Mensaje!,
            valido ? null : MotivosValidacion.Etiqueta(contexto.Motivo!),
            carnet?.Estudiante.NombreCompleto,
            carnet?.Estudiante.Universidad,
            carnet?.Estudiante.Carrera,
            carnet?.Numero,
            carnet?.FotoDataUrl,
            carnet?.VenceEn,
            carnet is null ? null : contexto.UsosHoy,
            opciones.LimiteUsosDiarios,
            contexto.VerificadoEnLinea,
            contexto.Advertencias,
            contexto.Ahora);
    }

    public Task<List<ValidacionDto>> RecientesAsync(Guid? validadorId, int limite, CancellationToken ct)
    {
        var consulta = db.Validaciones.AsNoTracking().AsQueryable();
        if (validadorId is not null)
        {
            consulta = consulta.Where(v => v.ValidadorId == validadorId);
        }

        return consulta
            .OrderByDescending(v => v.Fecha)
            .Take(Math.Clamp(limite, 1, 100))
            .Select(v => new ValidacionDto(
                v.Id,
                v.Fecha,
                v.Valido,
                v.Motivo,
                v.Carnet == null ? null : "PSJ-" + v.Carnet.SolicitadoEn.Year + "-" + v.Carnet.Correlativo.ToString("D5"),
                v.Carnet == null ? null : v.Carnet.Estudiante.NombreCompleto,
                v.Carnet == null ? null : v.Carnet.Estudiante.Universidad,
                v.Validador.Nombre,
                v.Linea,
                v.VerificadoEnLinea))
            .ToListAsync(ct);
    }
}
