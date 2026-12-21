using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasajeU.Server.Comun;
using PasajeU.Server.Datos;
using PasajeU.Server.Validaciones;
using PasajeU.Shared.Dtos;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Administracion;

[ApiController]
[Authorize(Roles = "ADMIN")]
[Route("api/reportes")]
public class ReportesController(PasajeUDbContext db) : ControllerBase
{
    [HttpGet("resumen")]
    public async Task<ResumenDto> Resumen(CancellationToken ct)
    {
        var ahora = DateTime.UtcNow;
        var hoy = Tiempo.InicioDelDiaUtc(ahora);
        var desde = hoy.AddDays(-6);

        var porEstado = await db.Carnets.GroupBy(c => c.Estado)
            .Select(g => new { g.Key, Cantidad = g.Count() }).ToListAsync(ct);
        var porUniversidad = await db.Carnets
            .Where(c => c.Estado == EstadoCarnet.ACTIVO)
            .GroupBy(c => c.Estudiante.Universidad)
            .Select(g => new { g.Key, Cantidad = g.Count() }).ToListAsync(ct);
        var validaciones = await db.Validaciones.AsNoTracking()
            .Where(v => v.Fecha >= desde)
            .Select(v => new { v.Fecha, v.Valido, v.Motivo, v.Linea })
            .ToListAsync(ct);
        var validadoresActivos = await db.Usuarios.CountAsync(u => u.Rol == Rol.VALIDADOR && u.Activo, ct);

        var dias = Enumerable.Range(0, 7)
            .Select(i => Tiempo.FechaLocal(desde.AddDays(i)))
            .Select(d => new ConteoDto(d.ToString("dd/MM"), validaciones.Count(v => v.Valido && Tiempo.FechaLocal(v.Fecha) == d)))
            .ToList();

        return new ResumenDto(
            porEstado.Sum(e => e.Cantidad),
            porEstado.Where(e => e.Key == EstadoCarnet.ACTIVO).Sum(e => e.Cantidad),
            porEstado.Where(e => e.Key == EstadoCarnet.SOLICITADO).Sum(e => e.Cantidad),
            validaciones.Count(v => v.Valido && v.Fecha >= hoy),
            validaciones.Count(v => !v.Valido && v.Fecha >= hoy),
            validadoresActivos,
            Enum.GetValues<EstadoCarnet>()
                .Select(e => new ConteoDto(e.ToString(), porEstado.Where(x => x.Key == e).Sum(x => x.Cantidad)))
                .ToList(),
            new[] { "UDI", "UPDS", "UPSA" }
                .Select(u => new ConteoDto(u, porUniversidad.Where(x => x.Key == u).Sum(x => x.Cantidad)))
                .ToList(),
            dias,
            validaciones.Where(v => !v.Valido)
                .GroupBy(v => v.Motivo)
                .Select(g => new ConteoDto(MotivosValidacion.Etiqueta(g.Key), g.Count()))
                .OrderByDescending(c => c.Cantidad)
                .ToList(),
            validaciones.Where(v => v.Valido)
                .GroupBy(v => v.Linea ?? "Sin línea")
                .Select(g => new ConteoDto(g.Key, g.Count()))
                .OrderByDescending(c => c.Cantidad)
                .ToList());
    }
}
