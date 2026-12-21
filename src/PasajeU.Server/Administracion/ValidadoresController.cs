using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasajeU.Server.Comun;
using PasajeU.Server.Datos;
using PasajeU.Server.Entidades;
using PasajeU.Shared.Dtos;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Administracion;

[ApiController]
[Authorize(Roles = "ADMIN")]
[Route("api/validadores")]
public class ValidadoresController(PasajeUDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<ValidadorDto>> Listar(CancellationToken ct)
    {
        var inicio = Tiempo.InicioDelDiaUtc(DateTime.UtcNow);
        return await db.Usuarios
            .Where(u => u.Rol == Rol.VALIDADOR)
            .OrderBy(u => u.Nombre)
            .Select(u => new ValidadorDto(
                u.Id, u.Nombre, u.Email, u.Linea ?? "", u.Activo,
                db.Validaciones.Count(v => v.ValidadorId == u.Id && v.Fecha >= inicio),
                u.CreadoEn))
            .ToListAsync(ct);
    }

    [HttpPost]
    public async Task<ValidadorDto> Crear(CrearValidadorDto dto, CancellationToken ct)
    {
        var email = (dto.Email ?? "").Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(dto.Nombre) || !email.Contains('@') || string.IsNullOrWhiteSpace(dto.Linea))
        {
            throw new ReglaNegocioException("Completa nombre, correo y línea");
        }
        if ((dto.Password ?? "").Length < 8)
        {
            throw new ReglaNegocioException("La contraseña debe tener al menos 8 caracteres");
        }
        if (await db.Usuarios.AnyAsync(u => u.Email == email, ct))
        {
            throw new ConflictoException("Ya existe un usuario con ese correo");
        }

        var usuario = new Usuario
        {
            Nombre = dto.Nombre.Trim(),
            Email = email,
            PasswordHash = Contrasenas.Hashear(dto.Password!),
            Rol = Rol.VALIDADOR,
            Linea = dto.Linea.Trim()
        };
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync(ct);
        return new ValidadorDto(usuario.Id, usuario.Nombre, usuario.Email, usuario.Linea, true, 0, usuario.CreadoEn);
    }

    [HttpPost("{id:guid}/activar")]
    public Task<IActionResult> Activar(Guid id, CancellationToken ct) => CambiarAsync(id, true, ct);

    [HttpPost("{id:guid}/desactivar")]
    public Task<IActionResult> Desactivar(Guid id, CancellationToken ct) => CambiarAsync(id, false, ct);

    private async Task<IActionResult> CambiarAsync(Guid id, bool activo, CancellationToken ct)
    {
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Id == id && u.Rol == Rol.VALIDADOR, ct)
                      ?? throw new NoEncontradoException("Validador no encontrado");
        usuario.Activo = activo;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
