using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using PasajeU.Server.Configuracion;
using PasajeU.Server.Entidades;
using PasajeU.Shared.Dtos;

namespace PasajeU.Server.Autenticacion;

public class ServicioTokens(OpcionesPasajeU opciones)
{
    public const string Emisor = "pasajeu";

    public static SymmetricSecurityKey Clave(string secreto) => new(Encoding.UTF8.GetBytes(secreto));

    public SesionDto CrearSesion(Usuario usuario)
    {
        var segundos = opciones.JwtMinutos * 60;
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = Emisor,
            Audience = Emisor,
            Expires = DateTime.UtcNow.AddSeconds(segundos),
            SigningCredentials = new SigningCredentials(Clave(opciones.JwtSecret), SecurityAlgorithms.HmacSha256),
            Subject = new ClaimsIdentity(
            [
                new Claim("sub", usuario.Id.ToString()),
                new Claim("name", usuario.Nombre),
                new Claim("email", usuario.Email),
                new Claim("role", usuario.Rol.ToString())
            ])
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return new SesionDto(token, segundos, ADto(usuario));
    }

    public static UsuarioDto ADto(Usuario u) => new(u.Id, u.Nombre, u.Email, u.Rol, u.Linea);
}
