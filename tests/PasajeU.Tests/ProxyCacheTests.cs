using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using PasajeU.Server.UniConnect;

namespace PasajeU.Tests;

public class ProxyCacheTests
{
    private sealed class UniConnectFalso : IServicioAcademico
    {
        public int Llamadas { get; private set; }
        public bool Caido { get; set; }

        public Task<InfoAcademica?> ConsultarAsync(string universidad, string codRegistro, CancellationToken ct = default)
        {
            Llamadas++;
            if (Caido)
            {
                throw new UniConnectNoDisponibleException("UniConnect no responde");
            }
            return Task.FromResult<InfoAcademica?>(new InfoAcademica(universidad, codRegistro, "1", "Ana", "Medicina", 5, "a@b.bo", "ACTIVO", DateTime.UtcNow));
        }

        public void Olvidar(string universidad, string codRegistro)
        {
        }
    }

    private static (ServicioAcademicoConCache Proxy, UniConnectFalso Real) Crear()
    {
        var real = new UniConnectFalso();
        var proxy = new ServicioAcademicoConCache(real, new MemoryCache(new MemoryCacheOptions()), Apoyo.Opciones(), NullLogger<ServicioAcademicoConCache>.Instance);
        return (proxy, real);
    }

    [Fact]
    public async Task La_segunda_consulta_sale_de_la_cache_sin_llamar_a_UniConnect()
    {
        var (proxy, real) = Crear();

        var primera = await proxy.ConsultarAsync("UPSA", "C1");
        var segunda = await proxy.ConsultarAsync("UPSA", "C1");

        Assert.Equal(1, real.Llamadas);
        Assert.Equal(OrigenDato.UNICONNECT, primera!.Origen);
        Assert.Equal(OrigenDato.CACHE, segunda!.Origen);
    }

    [Fact]
    public async Task Olvidar_obliga_a_consultar_de_nuevo()
    {
        var (proxy, real) = Crear();

        await proxy.ConsultarAsync("UPSA", "C1");
        proxy.Olvidar("UPSA", "C1");
        await proxy.ConsultarAsync("UPSA", "C1");

        Assert.Equal(2, real.Llamadas);
    }

    [Fact]
    public async Task Si_UniConnect_cae_devuelve_el_ultimo_dato_conocido()
    {
        var (proxy, real) = Crear();
        await proxy.ConsultarAsync("UPSA", "C1");
        proxy.Olvidar("UPSA", "C1");
        real.Caido = true;

        var respaldo = await proxy.ConsultarAsync("UPSA", "C1");

        Assert.Equal(OrigenDato.ULTIMO_CONOCIDO, respaldo!.Origen);
    }

    [Fact]
    public async Task Sin_datos_previos_y_UniConnect_caido_propaga_el_error()
    {
        var (proxy, real) = Crear();
        real.Caido = true;

        await Assert.ThrowsAsync<UniConnectNoDisponibleException>(() => proxy.ConsultarAsync("UPSA", "C9"));
    }
}
