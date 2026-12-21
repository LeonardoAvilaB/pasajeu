using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using PasajeU.Server.Autenticacion;
using PasajeU.Server.Comun;
using PasajeU.Server.Correo;
using PasajeU.Server.Datos;
using PasajeU.Server.Entidades;
using PasajeU.Server.UniConnect;
using PasajeU.Shared.Dtos;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Registro;

public partial class RegistroService(
    PasajeUDbContext db,
    UniConnectClient uniConnect,
    IEnvioCorreo correo,
    ServicioTokens tokens)
{
    private const int MinutosCodigo = 15;
    private const int MaximoIntentos = 5;

    public async Task<OpcionesRegistroDto> IniciarAsync(IniciarRegistroDto dto, CancellationToken ct)
    {
        var documento = Normalizar(dto.Documento);
        await VerificarSinCuentaAsync(documento, ct);

        var busqueda = await uniConnect.BuscarPorDocumentoAsync(documento, ct);
        var activos = busqueda.Datos.Where(r => r.Estado == "ACTIVO").ToList();

        if (activos.Count == 0)
        {
            throw new ReglaNegocioException(MensajeSinInscripcion(busqueda));
        }

        var opciones = activos
            .Select(r => new OpcionRegistroDto(r.Universidad, r.Carrera, r.Semestre, Enmascarar.Correo(r.Email)))
            .ToList();
        return new OpcionesRegistroDto(documento, activos[0].NombreCompleto, opciones);
    }

    public async Task<CodigoEnviadoDto> SolicitarCodigoAsync(SolicitarCodigoDto dto, CancellationToken ct)
    {
        var documento = Normalizar(dto.Documento);
        var universidad = (dto.Universidad ?? "").Trim().ToUpperInvariant();
        await VerificarSinCuentaAsync(documento, ct);

        var registro = await RegistroActivoAsync(documento, universidad, ct);
        var codigo = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

        var pendiente = await db.RegistrosPendientes
            .FirstOrDefaultAsync(r => r.Documento == documento && r.Universidad == universidad, ct);
        if (pendiente is null)
        {
            pendiente = new RegistroPendiente { Documento = documento, Universidad = universidad };
            db.RegistrosPendientes.Add(pendiente);
        }
        pendiente.CodigoHash = Hash(documento, codigo);
        pendiente.ExpiraEn = DateTime.UtcNow.AddMinutes(MinutosCodigo);
        pendiente.Intentos = 0;
        pendiente.CreadoEn = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        await correo.EnviarAsync(
            registro.Email,
            "Código de verificación PasajeU",
            $"Hola {registro.NombreCompleto}, tu código para activar tu cuenta de PasajeU es {codigo}. Vence en {MinutosCodigo} minutos.",
            ct);

        return new CodigoEnviadoDto(Enmascarar.Correo(registro.Email), MinutosCodigo);
    }

    public async Task<SesionDto> ConfirmarAsync(ConfirmarRegistroDto dto, CancellationToken ct)
    {
        var documento = Normalizar(dto.Documento);
        var universidad = (dto.Universidad ?? "").Trim().ToUpperInvariant();

        if ((dto.Password ?? "").Length < 8)
        {
            throw new ReglaNegocioException("La contraseña debe tener al menos 8 caracteres");
        }

        var pendiente = await db.RegistrosPendientes
                            .FirstOrDefaultAsync(r => r.Documento == documento && r.Universidad == universidad, ct)
                        ?? throw new ReglaNegocioException("Primero solicita el código de verificación");

        if (pendiente.ExpiraEn < DateTime.UtcNow)
        {
            throw new ReglaNegocioException("El código venció. Solicita uno nuevo");
        }
        if (pendiente.Intentos >= MaximoIntentos)
        {
            throw new ReglaNegocioException("Superaste el número de intentos. Solicita un código nuevo");
        }
        if (pendiente.CodigoHash != Hash(documento, (dto.Codigo ?? "").Trim()))
        {
            pendiente.Intentos++;
            await db.SaveChangesAsync(ct);
            throw new ReglaNegocioException($"Código incorrecto. Te quedan {MaximoIntentos - pendiente.Intentos} intentos");
        }

        await VerificarSinCuentaAsync(documento, ct);
        var registro = await RegistroActivoAsync(documento, universidad, ct);
        var email = registro.Email.Trim().ToLowerInvariant();

        if (await db.Usuarios.AnyAsync(u => u.Email == email, ct))
        {
            throw new ConflictoException("Ya existe una cuenta con ese correo institucional");
        }

        var usuario = new Usuario
        {
            Nombre = registro.NombreCompleto,
            Email = email,
            PasswordHash = Contrasenas.Hashear(dto.Password!),
            Rol = Rol.ESTUDIANTE
        };
        usuario.Estudiante = new Estudiante
        {
            Documento = documento,
            Universidad = registro.Universidad,
            CodRegistro = registro.CodRegistro,
            NombreCompleto = registro.NombreCompleto,
            Carrera = registro.Carrera,
            Semestre = registro.Semestre,
            EmailInstitucional = email,
            EstadoAcademico = registro.Estado,
            UltimaVerificacion = DateTime.UtcNow
        };

        db.Usuarios.Add(usuario);
        db.RegistrosPendientes.Remove(pendiente);
        await db.SaveChangesAsync(ct);

        return tokens.CrearSesion(usuario);
    }

    private async Task<AcademicRecord> RegistroActivoAsync(string documento, string universidad, CancellationToken ct)
    {
        var busqueda = await uniConnect.BuscarPorDocumentoAsync(documento, ct);
        var registro = busqueda.Datos.FirstOrDefault(r => r.Universidad == universidad);

        if (registro is null)
        {
            throw new ReglaNegocioException($"UniConnect no tiene registros del CI {documento} en {universidad}");
        }
        if (registro.Estado != "ACTIVO")
        {
            throw new ReglaNegocioException($"En {universidad} figuras como {registro.Estado}. Solo los estudiantes ACTIVOS pueden registrarse");
        }
        return registro;
    }

    private async Task VerificarSinCuentaAsync(string documento, CancellationToken ct)
    {
        if (await db.Estudiantes.AnyAsync(e => e.Documento == documento, ct))
        {
            throw new ConflictoException("Ya existe una cuenta con este CI. Inicia sesión con tu correo institucional");
        }
    }

    private static string MensajeSinInscripcion(BusquedaDocumento busqueda)
    {
        var caidas = busqueda.Fuentes.Where(f => !f.Disponible).Select(f => f.Universidad).ToList();
        var aviso = caidas.Count > 0 ? $" (no respondieron: {string.Join(", ", caidas)})" : "";

        if (busqueda.Datos.Count == 0)
        {
            return $"El CI {busqueda.Documento} no figura en ninguna universidad conectada a UniConnect{aviso}";
        }

        var estados = string.Join(", ", busqueda.Datos.Select(r => $"{r.Universidad}: {r.Estado}"));
        return $"No tienes una inscripción activa ({estados}). El pasaje estudiantil es solo para estudiantes ACTIVOS{aviso}";
    }

    private static string Normalizar(string? documento)
    {
        var limpio = (documento ?? "").Trim();
        if (!SoloDigitos().IsMatch(limpio))
        {
            throw new ReglaNegocioException("El CI debe tener entre 5 y 12 dígitos");
        }
        return limpio;
    }

    private static string Hash(string documento, string codigo)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{documento}:{codigo}")));
    }

    [GeneratedRegex(@"^\d{5,12}$")]
    private static partial Regex SoloDigitos();
}
