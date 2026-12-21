using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PasajeU.Server.Comun;
using PasajeU.Shared.Dtos;

namespace PasajeU.Server.Validaciones;

[ApiController]
[Route("api/validaciones")]
public class ValidacionesController(ValidacionesService servicio) : ControllerBase
{
    [Authorize(Roles = "VALIDADOR,ADMIN")]
    [HttpPost]
    public Task<ResultadoValidacionDto> Validar(ValidarQrDto dto, CancellationToken ct) =>
        servicio.ValidarAsync(User.Id(), dto.Token, ct);

    [Authorize(Roles = "VALIDADOR,ADMIN")]
    [HttpGet("mias")]
    public Task<List<ValidacionDto>> Mias([FromQuery] int limite = 15, CancellationToken ct = default) =>
        servicio.RecientesAsync(User.Id(), limite, ct);

    [Authorize(Roles = "ADMIN")]
    [HttpGet]
    public Task<List<ValidacionDto>> Recientes([FromQuery] int limite = 30, CancellationToken ct = default) =>
        servicio.RecientesAsync(null, limite, ct);
}
