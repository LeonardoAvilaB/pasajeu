using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PasajeU.Server.Comun;
using PasajeU.Shared.Dtos;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Carnets;

[ApiController]
[Route("api/carnets")]
public class CarnetsController(CarnetsService servicio) : ControllerBase
{
    [Authorize(Roles = "ESTUDIANTE")]
    [HttpGet("mio")]
    public async Task<ActionResult<CarnetDto>> Mio(CancellationToken ct)
    {
        var carnet = await servicio.ObtenerMioAsync(User.Id(), ct);
        return carnet is null ? NoContent() : carnet;
    }

    [Authorize(Roles = "ESTUDIANTE")]
    [HttpPost("solicitud")]
    [RequestSizeLimit(4 * 1024 * 1024)]
    public Task<CarnetDto> Solicitar(SolicitarCarnetDto dto, CancellationToken ct) =>
        servicio.SolicitarAsync(User.Id(), dto, User.Nombre(), ct);

    [Authorize(Roles = "ESTUDIANTE")]
    [HttpGet("mio/qr")]
    public Task<QrCarnetDto> Qr(CancellationToken ct) => servicio.GenerarQrAsync(User.Id(), ct);

    [Authorize(Roles = "ADMIN")]
    [HttpGet]
    public Task<PaginaDto<CarnetResumenDto>> Listar(
        [FromQuery] EstadoCarnet? estado,
        [FromQuery] string? universidad,
        [FromQuery] string? buscar,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamano = 20,
        CancellationToken ct = default) =>
        servicio.ListarAsync(estado, universidad, buscar, pagina, tamano, ct);

    [Authorize(Roles = "ADMIN")]
    [HttpGet("{id:guid}")]
    public Task<CarnetDto> Obtener(Guid id, CancellationToken ct) => servicio.ObtenerAsync(id, ct);

    [Authorize(Roles = "ADMIN")]
    [HttpGet("{id:guid}/validaciones")]
    public Task<List<ValidacionDto>> Validaciones(Guid id, CancellationToken ct) => servicio.ValidacionesAsync(id, ct);

    [Authorize(Roles = "ADMIN")]
    [HttpPost("{id:guid}/aprobar")]
    public Task<CarnetDto> Aprobar(Guid id, CancellationToken ct) => servicio.AprobarAsync(id, User.Nombre(), ct);

    [Authorize(Roles = "ADMIN")]
    [HttpPost("{id:guid}/rechazar")]
    public Task<CarnetDto> Rechazar(Guid id, MotivoDto dto, CancellationToken ct) => servicio.RechazarAsync(id, dto.Motivo, User.Nombre(), ct);

    [Authorize(Roles = "ADMIN")]
    [HttpPost("{id:guid}/suspender")]
    public Task<CarnetDto> Suspender(Guid id, MotivoDto dto, CancellationToken ct) => servicio.SuspenderAsync(id, dto.Motivo, User.Nombre(), ct);

    [Authorize(Roles = "ADMIN")]
    [HttpPost("{id:guid}/reactivar")]
    public Task<CarnetDto> Reactivar(Guid id, CancellationToken ct) => servicio.ReactivarAsync(id, User.Nombre(), ct);
}
