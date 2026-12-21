using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PasajeU.Server.Revalidacion;
using PasajeU.Server.UniConnect;
using PasajeU.Shared.Dtos;

namespace PasajeU.Server.Administracion;

[ApiController]
[Authorize(Roles = "ADMIN")]
[Route("api/admin")]
public class AdminController(ServicioRevalidacion revalidacion, EstadoRevalidacion estado, UniConnectClient uniConnect) : ControllerBase
{
    [HttpPost("revalidar")]
    public Task<ResultadoRevalidacionDto> Revalidar(CancellationToken ct) => revalidacion.EjecutarAsync(ct);

    [HttpGet("revalidacion")]
    public ActionResult<ResultadoRevalidacionDto> UltimaRevalidacion() =>
        estado.Ultimo is null ? NoContent() : estado.Ultimo;

    [HttpGet("universidades")]
    public async Task<List<EstadoUniversidadDto>> Universidades(CancellationToken ct)
    {
        try
        {
            var lista = await uniConnect.EstadoUniversidadesAsync(ct);
            return lista.Select(u => new EstadoUniversidadDto(u.Universidad, u.Disponible, u.TiempoRespuestaMs, u.Error)).ToList();
        }
        catch (UniConnectNoDisponibleException ex)
        {
            return [new EstadoUniversidadDto("UniConnect", false, null, ex.Message)];
        }
    }
}
