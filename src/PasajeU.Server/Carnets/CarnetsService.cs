using Microsoft.EntityFrameworkCore;
using PasajeU.Server.Comun;
using PasajeU.Server.Datos;
using PasajeU.Server.Entidades;
using PasajeU.Server.Notificaciones;
using PasajeU.Server.UniConnect;
using PasajeU.Shared.Dtos;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Carnets;

public class CarnetsService(
    PasajeUDbContext db,
    MaquinaEstadosCarnet maquina,
    PublicadorEventosCarnet publicador,
    IServicioAcademico academico,
    ServicioQr qr,
    Configuracion.OpcionesPasajeU opciones)
{
    private const int MaximoFotoBytes = 2 * 1024 * 1024;
    private static readonly string[] TiposFoto = ["image/jpeg", "image/png"];

    public async Task<CarnetDto?> ObtenerMioAsync(Guid usuarioId, CancellationToken ct)
    {
        var estudiante = await EstudianteDeAsync(usuarioId, ct);
        var carnet = await ConDetalle()
            .Where(c => c.EstudianteId == estudiante.Id)
            .OrderByDescending(c => c.SolicitadoEn)
            .FirstOrDefaultAsync(ct);

        if (carnet is null)
        {
            return null;
        }

        await VencerSiCorrespondeAsync(carnet, ct);
        return MapeoCarnets.ADto(carnet, await UsosHoyAsync(carnet.Id, ct));
    }

    public async Task<CarnetDto> SolicitarAsync(Guid usuarioId, SolicitarCarnetDto dto, string actor, CancellationToken ct)
    {
        var estudiante = await EstudianteDeAsync(usuarioId, ct);

        var vigente = await db.Carnets.AnyAsync(c => c.EstudianteId == estudiante.Id &&
            (c.Estado == EstadoCarnet.SOLICITADO || c.Estado == EstadoCarnet.ACTIVO || c.Estado == EstadoCarnet.SUSPENDIDO), ct);
        if (vigente)
        {
            throw new ConflictoException("Ya tienes un carnet en trámite o vigente");
        }

        var tipo = (dto.FotoTipo ?? "").ToLowerInvariant();
        if (!TiposFoto.Contains(tipo))
        {
            throw new ReglaNegocioException("La foto debe ser JPG o PNG");
        }

        byte[] foto;
        try
        {
            foto = Convert.FromBase64String(dto.FotoBase64 ?? "");
        }
        catch (FormatException)
        {
            throw new ReglaNegocioException("La foto no tiene un formato válido");
        }
        if (foto.Length == 0 || foto.Length > MaximoFotoBytes)
        {
            throw new ReglaNegocioException("La foto debe pesar menos de 2 MB");
        }

        academico.Olvidar(estudiante.Universidad, estudiante.CodRegistro);
        var info = await academico.ConsultarAsync(estudiante.Universidad, estudiante.CodRegistro, ct)
                   ?? throw new ReglaNegocioException("UniConnect ya no encuentra tu registro académico");
        estudiante.ActualizarDesde(info);

        if (!info.Activo)
        {
            await db.SaveChangesAsync(ct);
            throw new ReglaNegocioException($"UniConnect indica que tu estado es {info.Estado}. Solo los estudiantes ACTIVOS pueden solicitar el carnet");
        }

        var carnet = new Carnet
        {
            EstudianteId = estudiante.Id,
            Estudiante = estudiante,
            FotoDatos = foto,
            FotoTipo = tipo,
            SolicitadoEn = DateTime.UtcNow
        };
        db.Carnets.Add(carnet);
        await db.SaveChangesAsync(ct);

        var evento = maquina.Registrar(carnet, actor);
        await db.SaveChangesAsync(ct);
        await publicador.PublicarAsync(evento with { Numero = carnet.Numero }, ct);

        return MapeoCarnets.ADto(carnet, 0);
    }

    public async Task<QrCarnetDto> GenerarQrAsync(Guid usuarioId, CancellationToken ct)
    {
        var estudiante = await EstudianteDeAsync(usuarioId, ct);
        var carnet = await ConDetalle()
                         .Where(c => c.EstudianteId == estudiante.Id)
                         .OrderByDescending(c => c.SolicitadoEn)
                         .FirstOrDefaultAsync(ct)
                     ?? throw new NoEncontradoException("Todavía no solicitaste tu carnet");

        await VencerSiCorrespondeAsync(carnet, ct);
        if (!carnet.EstadoActual.PermiteQr)
        {
            throw new ConflictoException($"Tu carnet está {carnet.Estado} y no puede generar QR");
        }

        var (token, expira) = qr.Generar(carnet);
        return new QrCarnetDto(token, ServicioQr.ImagenPng(token), expira, opciones.QrVigenciaSegundos);
    }

    public async Task<PaginaDto<CarnetResumenDto>> ListarAsync(EstadoCarnet? estado, string? universidad, string? buscar, int pagina, int tamano, CancellationToken ct)
    {
        pagina = Math.Max(1, pagina);
        tamano = Math.Clamp(tamano, 5, 100);

        var consulta = db.Carnets.Include(c => c.Estudiante).AsNoTracking().AsQueryable();
        if (estado is not null)
        {
            consulta = consulta.Where(c => c.Estado == estado);
        }
        if (!string.IsNullOrWhiteSpace(universidad))
        {
            consulta = consulta.Where(c => c.Estudiante.Universidad == universidad.ToUpper());
        }
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = $"%{buscar.Trim()}%";
            consulta = consulta.Where(c => EF.Functions.ILike(c.Estudiante.NombreCompleto, texto) ||
                                           EF.Functions.ILike(c.Estudiante.Documento, texto));
        }

        var total = await consulta.CountAsync(ct);
        var datos = await consulta
            .OrderBy(c => c.Estado == EstadoCarnet.SOLICITADO ? 0 : 1)
            .ThenByDescending(c => c.SolicitadoEn)
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .ToListAsync(ct);

        return new PaginaDto<CarnetResumenDto>(datos.Select(MapeoCarnets.AResumen).ToList(), total, pagina, tamano);
    }

    public async Task<CarnetDto> ObtenerAsync(Guid id, CancellationToken ct)
    {
        var carnet = await CargarAsync(id, ct);
        await VencerSiCorrespondeAsync(carnet, ct);
        return MapeoCarnets.ADto(carnet, await UsosHoyAsync(carnet.Id, ct));
    }

    public async Task<CarnetDto> AprobarAsync(Guid id, string actor, CancellationToken ct)
    {
        var carnet = await CargarAsync(id, ct);
        var info = await VerificarActivoAsync(carnet, ct);
        if (!info.Activo)
        {
            throw new ConflictoException($"No se puede aprobar: UniConnect indica que el estudiante está {info.Estado}");
        }
        return await AplicarAsync(carnet, maquina.Aprobar(carnet, actor), ct);
    }

    public async Task<CarnetDto> RechazarAsync(Guid id, string motivo, string actor, CancellationToken ct)
    {
        var carnet = await CargarAsync(id, ct);
        return await AplicarAsync(carnet, maquina.Rechazar(carnet, Motivo(motivo), actor), ct);
    }

    public async Task<CarnetDto> SuspenderAsync(Guid id, string motivo, string actor, CancellationToken ct)
    {
        var carnet = await CargarAsync(id, ct);
        return await AplicarAsync(carnet, maquina.Suspender(carnet, Motivo(motivo), actor), ct);
    }

    public async Task<CarnetDto> ReactivarAsync(Guid id, string actor, CancellationToken ct)
    {
        var carnet = await CargarAsync(id, ct);
        if (await VencerSiCorrespondeAsync(carnet, ct))
        {
            throw new ConflictoException("El carnet ya venció; el estudiante debe solicitar uno nuevo");
        }

        var info = await VerificarActivoAsync(carnet, ct);
        if (!info.Activo)
        {
            throw new ConflictoException($"No se puede reactivar: UniConnect indica que el estudiante está {info.Estado}");
        }
        return await AplicarAsync(carnet, maquina.Reactivar(carnet, "Reactivado por la Secretaría de Movilidad", actor), ct);
    }

    public async Task<List<ValidacionDto>> ValidacionesAsync(Guid id, CancellationToken ct)
    {
        return await db.Validaciones
            .Where(v => v.CarnetId == id)
            .OrderByDescending(v => v.Fecha)
            .Take(30)
            .Select(v => new ValidacionDto(v.Id, v.Fecha, v.Valido, v.Motivo, null, null, null, v.Validador.Nombre, v.Linea, v.VerificadoEnLinea))
            .ToListAsync(ct);
    }

    public async Task<bool> VencerSiCorrespondeAsync(Carnet carnet, CancellationToken ct)
    {
        if (carnet.Estado is not (EstadoCarnet.ACTIVO or EstadoCarnet.SUSPENDIDO) || carnet.VenceEn is null || carnet.VenceEn > DateTime.UtcNow)
        {
            return false;
        }

        var evento = maquina.Vencer(carnet, "Sistema");
        await db.SaveChangesAsync(ct);
        await publicador.PublicarAsync(evento, ct);
        return true;
    }

    private async Task<InfoAcademica> VerificarActivoAsync(Carnet carnet, CancellationToken ct)
    {
        academico.Olvidar(carnet.Estudiante.Universidad, carnet.Estudiante.CodRegistro);
        var info = await academico.ConsultarAsync(carnet.Estudiante.Universidad, carnet.Estudiante.CodRegistro, ct)
                   ?? throw new ConflictoException("UniConnect ya no encuentra el registro académico del estudiante");
        carnet.Estudiante.ActualizarDesde(info);
        return info;
    }

    private async Task<CarnetDto> AplicarAsync(Carnet carnet, EventoCarnet evento, CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
        await publicador.PublicarAsync(evento, ct);
        return MapeoCarnets.ADto(carnet, await UsosHoyAsync(carnet.Id, ct));
    }

    private async Task<Carnet> CargarAsync(Guid id, CancellationToken ct)
    {
        return await ConDetalle().FirstOrDefaultAsync(c => c.Id == id, ct)
               ?? throw new NoEncontradoException("Carnet no encontrado");
    }

    private IQueryable<Carnet> ConDetalle() => db.Carnets.Include(c => c.Estudiante).Include(c => c.Historial);

    private async Task<Estudiante> EstudianteDeAsync(Guid usuarioId, CancellationToken ct)
    {
        return await db.Estudiantes.FirstOrDefaultAsync(e => e.UsuarioId == usuarioId, ct)
               ?? throw new ProhibidoException("Solo los estudiantes tienen carnet");
    }

    private Task<int> UsosHoyAsync(Guid carnetId, CancellationToken ct)
    {
        var inicio = Tiempo.InicioDelDiaUtc(DateTime.UtcNow);
        return db.Validaciones.CountAsync(v => v.CarnetId == carnetId && v.Valido && v.Fecha >= inicio, ct);
    }

    private static string Motivo(string? motivo)
    {
        var texto = (motivo ?? "").Trim();
        if (texto.Length < 5)
        {
            throw new ReglaNegocioException("Escribe un motivo de al menos 5 caracteres");
        }
        return texto.Length > 300 ? texto[..300] : texto;
    }
}
