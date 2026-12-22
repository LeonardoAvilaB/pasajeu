using PasajeU.Server.Carnets;

namespace PasajeU.Tests;

public class ServicioQrTests
{
    private readonly ServicioQr qr = new(Apoyo.Opciones());

    [Fact]
    public void El_token_generado_se_puede_leer_y_conserva_carnet_y_version()
    {
        var carnet = Apoyo.Carnet();
        carnet.VersionQr = 3;

        var (token, expira) = qr.Generar(carnet);
        var leido = qr.Leer(token);

        Assert.NotNull(leido);
        Assert.Equal(carnet.Id, leido.CarnetId);
        Assert.Equal(3, leido.Version);
        Assert.True(Math.Abs((leido.ExpiraEn - expira).TotalSeconds) < 1);
    }

    [Fact]
    public void Un_token_alterado_no_pasa_la_firma()
    {
        var (token, _) = qr.Generar(Apoyo.Carnet());
        var alterado = token[..^1] + (token[^1] == 'A' ? 'B' : 'A');

        Assert.Null(qr.Leer(alterado));
        Assert.Null(qr.Leer("cualquier texto"));
    }

    [Fact]
    public void Un_token_firmado_con_otra_clave_no_es_valido()
    {
        var ajeno = new ServicioQr(Apoyo.Opciones(claveQr: 'z'));
        var (token, _) = ajeno.Generar(Apoyo.Carnet());

        Assert.Null(qr.Leer(token));
    }

    [Fact]
    public void La_imagen_del_QR_es_un_PNG_en_data_url()
    {
        var imagen = ServicioQr.ImagenPng("PSJ1.prueba");
        Assert.StartsWith("data:image/png;base64,", imagen);
    }
}
