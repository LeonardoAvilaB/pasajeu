using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace PasajeU.Client.Servicios;

public class EstadoAutenticacion : AuthenticationStateProvider, IDisposable
{
    private readonly SesionService sesion;

    public EstadoAutenticacion(SesionService sesion)
    {
        this.sesion = sesion;
        sesion.Cambio += Notificar;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        await sesion.CargarAsync();
        var usuario = sesion.Usuario;
        if (usuario is null)
        {
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        var identidad = new ClaimsIdentity(
        [
            new Claim("sub", usuario.Id.ToString()),
            new Claim("name", usuario.Nombre),
            new Claim("email", usuario.Email),
            new Claim("role", usuario.Rol.ToString())
        ], "pasajeu", "name", "role");
        return new AuthenticationState(new ClaimsPrincipal(identidad));
    }

    private void Notificar() => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    public void Dispose() => sesion.Cambio -= Notificar;
}
