using PasajeU.Server.Carnets;
using PasajeU.Server.Comun;
using PasajeU.Shared.Enums;

namespace PasajeU.Tests;

public class EstadosCarnetTests
{
    private readonly MaquinaEstadosCarnet maquina = new(Apoyo.Opciones());

    [Fact]
    public void Aprobar_una_solicitud_la_activa_con_vigencia_y_nuevo_QR()
    {
        var carnet = Apoyo.Carnet(EstadoCarnet.SOLICITADO);
        var versionAnterior = carnet.VersionQr;

        var evento = maquina.Aprobar(carnet, "Admin");

        Assert.Equal(EstadoCarnet.ACTIVO, carnet.Estado);
        Assert.NotNull(carnet.VenceEn);
        Assert.Equal(versionAnterior + 1, carnet.VersionQr);
        Assert.Equal(TipoNotificacion.CARNET_APROBADO, evento.Tipo);
        Assert.Single(carnet.Historial, h => h.De == EstadoCarnet.SOLICITADO && h.A == EstadoCarnet.ACTIVO);
    }

    [Fact]
    public void Suspender_y_reactivar_registra_cada_transicion_en_el_historial()
    {
        var carnet = Apoyo.Carnet();

        maquina.Suspender(carnet, "Uso indebido reportado", "Admin");
        maquina.Reactivar(carnet, "Revisado", "Admin");

        Assert.Equal(EstadoCarnet.ACTIVO, carnet.Estado);
        Assert.Null(carnet.Motivo);
        Assert.Equal(
            [EstadoCarnet.SUSPENDIDO, EstadoCarnet.ACTIVO],
            carnet.Historial.Select(h => h.A).ToList());
    }

    [Fact]
    public void Solo_el_estado_activo_permite_validar_y_mostrar_QR()
    {
        foreach (var estado in Enum.GetValues<EstadoCarnet>())
        {
            var reglas = Apoyo.Carnet(estado).EstadoActual;
            Assert.Equal(estado == EstadoCarnet.ACTIVO, reglas.PermiteValidar);
            Assert.Equal(estado == EstadoCarnet.ACTIVO, reglas.PermiteQr);
        }
    }

    [Theory]
    [InlineData(EstadoCarnet.ACTIVO)]
    [InlineData(EstadoCarnet.SUSPENDIDO)]
    [InlineData(EstadoCarnet.VENCIDO)]
    [InlineData(EstadoCarnet.RECHAZADO)]
    public void No_se_puede_aprobar_un_carnet_que_no_esta_en_revision(EstadoCarnet estado)
    {
        var carnet = Apoyo.Carnet(estado);
        Assert.Throws<ConflictoException>(() => maquina.Aprobar(carnet, "Admin"));
    }

    [Theory]
    [InlineData(EstadoCarnet.VENCIDO)]
    [InlineData(EstadoCarnet.RECHAZADO)]
    public void Los_estados_finales_no_admiten_ninguna_transicion(EstadoCarnet estado)
    {
        var carnet = Apoyo.Carnet(estado);
        Assert.True(carnet.EstadoActual.EsFinal);
        Assert.Throws<ConflictoException>(() => maquina.Suspender(carnet, "x", "Admin"));
        Assert.Throws<ConflictoException>(() => maquina.Reactivar(carnet, "x", "Admin"));
    }
}
