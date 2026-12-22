using PasajeU.Server.Carnets;
using PasajeU.Server.Entidades;
using PasajeU.Server.UniConnect;
using PasajeU.Server.Validaciones;
using PasajeU.Server.Validaciones.Cadena;
using PasajeU.Shared.Enums;

namespace PasajeU.Tests;

public class CadenaValidacionTests
{
    private sealed class AcademicoFalso(Func<InfoAcademica?> respuesta) : IServicioAcademico
    {
        public int Consultas { get; private set; }

        public Task<InfoAcademica?> ConsultarAsync(string universidad, string codRegistro, CancellationToken ct = default)
        {
            Consultas++;
            return Task.FromResult(respuesta());
        }

        public void Olvidar(string universidad, string codRegistro)
        {
        }
    }

    private static InfoAcademica Info(string estado) =>
        new("UDI", "UDI-2021-0042", "8218004", "Bruno Medina Villarroel", "Economía", 7, "bruno.medina@university.edu", estado, DateTime.UtcNow);

    private static (ManejadorValidacion Cadena, AcademicoFalso Academico) Construir(
        Server.Datos.PasajeUDbContext db, Func<InfoAcademica?> uniconnect, int limite = 6)
    {
        var opciones = Apoyo.Opciones(limite);
        var maquina = new MaquinaEstadosCarnet(opciones);
        var academico = new AcademicoFalso(uniconnect);
        var cadena = new CadenaValidacion(
            new FirmaQrManejador(new ServicioQr(opciones)),
            new QrVigenteManejador(),
            new CarnetExistenteManejador(db),
            new VigenciaCarnetManejador(maquina),
            new EstadoCarnetManejador(),
            new InscripcionActivaManejador(academico, maquina),
            new LimiteUsosManejador(db, opciones)).Construir();
        return (cadena, academico);
    }

    private static async Task<(Server.Datos.PasajeUDbContext Db, Carnet Carnet, string Token)> Preparar(EstadoCarnet estado = EstadoCarnet.ACTIVO)
    {
        var db = Apoyo.BaseDeDatos();
        var carnet = Apoyo.Carnet(estado);
        db.Carnets.Add(carnet);
        await db.SaveChangesAsync();
        var (token, _) = new ServicioQr(Apoyo.Opciones()).Generar(carnet);
        return (db, carnet, token);
    }

    [Fact]
    public async Task Un_carnet_activo_de_un_estudiante_ACTIVO_pasa_toda_la_cadena()
    {
        var (db, _, token) = await Preparar();
        var (cadena, academico) = Construir(db, () => Info("ACTIVO"));
        var contexto = new ContextoValidacion(token, DateTime.UtcNow);

        await cadena.ManejarAsync(contexto, default);

        Assert.False(contexto.Rechazado);
        Assert.Equal(1, contexto.UsosHoy);
        Assert.Equal(1, academico.Consultas);
    }

    [Fact]
    public async Task Un_QR_falso_se_rechaza_en_el_primer_eslabon_sin_consultar_UniConnect()
    {
        var (db, _, _) = await Preparar();
        var (cadena, academico) = Construir(db, () => Info("ACTIVO"));
        var contexto = new ContextoValidacion("PSJ1.falso.1.2.3", DateTime.UtcNow);

        await cadena.ManejarAsync(contexto, default);

        Assert.True(contexto.Rechazado);
        Assert.Equal(MotivosValidacion.QrInvalido, contexto.Motivo);
        Assert.Equal(0, academico.Consultas);
    }

    [Fact]
    public async Task Un_QR_vencido_se_rechaza_aunque_el_carnet_este_activo()
    {
        var (db, _, token) = await Preparar();
        var (cadena, _) = Construir(db, () => Info("ACTIVO"));
        var contexto = new ContextoValidacion(token, DateTime.UtcNow.AddMinutes(10));

        await cadena.ManejarAsync(contexto, default);

        Assert.Equal(MotivosValidacion.QrExpirado, contexto.Motivo);
    }

    [Fact]
    public async Task Un_carnet_suspendido_se_rechaza_antes_de_preguntar_a_UniConnect()
    {
        var (db, _, token) = await Preparar(EstadoCarnet.SUSPENDIDO);
        var (cadena, academico) = Construir(db, () => Info("ACTIVO"));
        var contexto = new ContextoValidacion(token, DateTime.UtcNow);

        await cadena.ManejarAsync(contexto, default);

        Assert.Equal(MotivosValidacion.CarnetSuspendido, contexto.Motivo);
        Assert.Equal(0, academico.Consultas);
    }

    [Fact]
    public async Task Si_UniConnect_reporta_GRADUADO_se_rechaza_y_el_carnet_se_suspende_solo()
    {
        var (db, carnet, token) = await Preparar();
        var (cadena, _) = Construir(db, () => Info("GRADUADO"));
        var contexto = new ContextoValidacion(token, DateTime.UtcNow);

        await cadena.ManejarAsync(contexto, default);

        Assert.Equal(MotivosValidacion.InscripcionInactiva, contexto.Motivo);
        Assert.Equal(EstadoCarnet.SUSPENDIDO, carnet.Estado);
        Assert.True(carnet.SuspensionAutomatica);
        Assert.Single(contexto.Eventos);
    }

    [Fact]
    public async Task Si_UniConnect_no_responde_se_usa_la_ultima_verificacion_reciente()
    {
        var (db, _, token) = await Preparar();
        var (cadena, _) = Construir(db, () => throw new UniConnectNoDisponibleException("caído"));
        var contexto = new ContextoValidacion(token, DateTime.UtcNow);

        await cadena.ManejarAsync(contexto, default);

        Assert.False(contexto.Rechazado);
        Assert.False(contexto.VerificadoEnLinea);
        Assert.NotEmpty(contexto.Advertencias);
    }

    [Fact]
    public async Task Al_llegar_al_limite_diario_se_rechaza_el_siguiente_uso()
    {
        var (db, carnet, token) = await Preparar();
        var validador = new Usuario { Nombre = "Chofer", Email = "chofer@pasajeu.bo", Rol = Rol.VALIDADOR };
        db.Usuarios.Add(validador);
        for (var i = 0; i < 2; i++)
        {
            db.Validaciones.Add(new Validacion { CarnetId = carnet.Id, ValidadorId = validador.Id, Valido = true, Motivo = MotivosValidacion.Valido, Fecha = DateTime.UtcNow.AddMinutes(-i - 1) });
        }
        await db.SaveChangesAsync();
        var (cadena, _) = Construir(db, () => Info("ACTIVO"), limite: 2);
        var contexto = new ContextoValidacion(token, DateTime.UtcNow);

        await cadena.ManejarAsync(contexto, default);

        Assert.Equal(MotivosValidacion.LimiteDiario, contexto.Motivo);
    }
}
