using Microsoft.Extensions.Caching.Memory;
using PasajeU.Server.Configuracion;

namespace PasajeU.Server.UniConnect;

public class ServicioAcademicoConCache(
    ServicioAcademicoUniConnect real,
    IMemoryCache cache,
    OpcionesPasajeU opciones,
    ILogger<ServicioAcademicoConCache> logger) : IServicioAcademico
{
    private static readonly TimeSpan DuracionUltimoConocido = TimeSpan.FromHours(24);

    public async Task<InfoAcademica?> ConsultarAsync(string universidad, string codRegistro, CancellationToken ct = default)
    {
        var clave = Clave(universidad, codRegistro);
        if (cache.TryGetValue<InfoAcademica>(clave, out var guardado) && guardado is not null)
        {
            return guardado with { Origen = OrigenDato.CACHE };
        }

        try
        {
            var info = await real.ConsultarAsync(universidad, codRegistro, ct);
            if (info is not null)
            {
                cache.Set(clave, info, TimeSpan.FromMinutes(opciones.CacheAcademicaMinutos));
                cache.Set(ClaveUltimo(universidad, codRegistro), info, DuracionUltimoConocido);
            }
            return info;
        }
        catch (UniConnectNoDisponibleException)
        {
            if (cache.TryGetValue<InfoAcademica>(ClaveUltimo(universidad, codRegistro), out var ultimo) && ultimo is not null)
            {
                logger.LogWarning("UniConnect no responde; se usa el último dato conocido de {Universidad}/{Codigo}", universidad, codRegistro);
                return ultimo with { Origen = OrigenDato.ULTIMO_CONOCIDO };
            }
            throw;
        }
    }

    public void Olvidar(string universidad, string codRegistro) => cache.Remove(Clave(universidad, codRegistro));

    private static string Clave(string universidad, string codigo) => $"academico:{universidad}:{codigo}";

    private static string ClaveUltimo(string universidad, string codigo) => $"academico-ultimo:{universidad}:{codigo}";
}
