using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PasajeU.Shared.Dtos;

namespace PasajeU.Server.Registro;

[ApiController]
[AllowAnonymous]
[Route("api/registro")]
public class RegistroController(RegistroService servicio) : ControllerBase
{
    [HttpPost("iniciar")]
    public Task<OpcionesRegistroDto> Iniciar(IniciarRegistroDto dto, CancellationToken ct) => servicio.IniciarAsync(dto, ct);

    [HttpPost("codigo")]
    public Task<CodigoEnviadoDto> SolicitarCodigo(SolicitarCodigoDto dto, CancellationToken ct) => servicio.SolicitarCodigoAsync(dto, ct);

    [HttpPost("confirmar")]
    public Task<SesionDto> Confirmar(ConfirmarRegistroDto dto, CancellationToken ct) => servicio.ConfirmarAsync(dto, ct);
}
