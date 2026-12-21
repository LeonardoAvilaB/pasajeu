using System.Security.Claims;

namespace PasajeU.Server.Comun;

public static class UsuarioActual
{
    public static Guid Id(this ClaimsPrincipal usuario)
    {
        var valor = usuario.FindFirstValue("sub");
        return Guid.TryParse(valor, out var id) ? id : throw new NoAutorizadoException("Sesión no válida");
    }

    public static string Nombre(this ClaimsPrincipal usuario) => usuario.FindFirstValue("name") ?? "Sistema";
}
