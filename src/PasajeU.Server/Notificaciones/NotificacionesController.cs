using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasajeU.Server.Comun;
using PasajeU.Server.Datos;
using PasajeU.Shared.Dtos;

namespace PasajeU.Server.Notificaciones;

[ApiController]
[Authorize]
[Route("api/notificaciones")]
public class NotificacionesController(PasajeUDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<List<NotificacionDto>> Mias(CancellationToken ct)
    {
        var id = User.Id();
        return db.Notificaciones
            .Where(n => n.UsuarioId == id)
            .OrderByDescending(n => n.Fecha)
            .Take(50)
            .Select(n => new NotificacionDto(n.Id, n.Tipo, n.Titulo, n.Mensaje, n.Leida, n.Fecha))
            .ToListAsync(ct);
    }

    [HttpGet("no-leidas")]
    public async Task<int> NoLeidas(CancellationToken ct)
    {
        var id = User.Id();
        return await db.Notificaciones.CountAsync(n => n.UsuarioId == id && !n.Leida, ct);
    }

    [HttpPost("{notificacionId:guid}/leida")]
    public async Task<IActionResult> MarcarLeida(Guid notificacionId, CancellationToken ct)
    {
        var id = User.Id();
        var notificacion = await db.Notificaciones.FirstOrDefaultAsync(n => n.Id == notificacionId && n.UsuarioId == id, ct)
                           ?? throw new NoEncontradoException("Notificación no encontrada");
        notificacion.Leida = true;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPost("leer-todas")]
    public async Task<IActionResult> LeerTodas(CancellationToken ct)
    {
        var id = User.Id();
        await db.Notificaciones.Where(n => n.UsuarioId == id && !n.Leida)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.Leida, true), ct);
        return NoContent();
    }
}
