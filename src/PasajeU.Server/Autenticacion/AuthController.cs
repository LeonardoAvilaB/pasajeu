using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasajeU.Server.Comun;
using PasajeU.Server.Datos;
using PasajeU.Shared.Dtos;

namespace PasajeU.Server.Autenticacion;

[ApiController]
[Route("api/auth")]
public class AuthController(PasajeUDbContext db, ServicioTokens tokens) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<SesionDto> Login(LoginDto dto, CancellationToken ct)
    {
        var email = (dto.Email ?? "").Trim().ToLowerInvariant();
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);

        if (usuario is null || !Contrasenas.Verificar(dto.Password ?? "", usuario.PasswordHash))
        {
            throw new NoAutorizadoException("Correo o contraseña incorrectos");
        }
        if (!usuario.Activo)
        {
            throw new ProhibidoException("Tu cuenta está desactivada. Comunícate con la Secretaría de Movilidad");
        }

        return tokens.CrearSesion(usuario);
    }

    [Authorize]
    [HttpGet("yo")]
    public async Task<UsuarioDto> Yo(CancellationToken ct)
    {
        var usuario = await db.Usuarios.FindAsync([User.Id()], ct)
                      ?? throw new NoAutorizadoException("La cuenta ya no existe");
        return ServicioTokens.ADto(usuario);
    }
}
