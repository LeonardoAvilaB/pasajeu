using Microsoft.EntityFrameworkCore;
using PasajeU.Server.Configuracion;
using PasajeU.Server.Datos;
using PasajeU.Server.Entidades;
using PasajeU.Shared.Enums;

namespace PasajeU.Tests;

public static class Apoyo
{
    public static OpcionesPasajeU Opciones(int limiteUsos = 6, int vigenciaQr = 300, char claveQr = 'q') => new()
    {
        CadenaConexion = "",
        JwtSecret = new string('j', 40),
        JwtMinutos = 60,
        QrSecret = new string(claveQr, 40),
        QrVigenciaSegundos = vigenciaQr,
        UniConnectUrl = "http://localhost/api",
        UniConnectEmail = "pasajeu@sistemas.uniconnect.bo",
        UniConnectPassword = "x",
        UniConnectTimeoutMs = 1000,
        CacheAcademicaMinutos = 10,
        CarnetVigenciaMeses = 6,
        LimiteUsosDiarios = limiteUsos,
        RevalidacionMinutos = 60,
        AvisoVencimientoDias = 15
    };

    public static PasajeUDbContext BaseDeDatos() =>
        new(new DbContextOptionsBuilder<PasajeUDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    public static Carnet Carnet(EstadoCarnet estado = EstadoCarnet.ACTIVO, string estadoAcademico = "ACTIVO")
    {
        var usuario = new Usuario { Nombre = "Bruno Medina Villarroel", Email = "bruno.medina@university.edu", Rol = Rol.ESTUDIANTE };
        var estudiante = new Estudiante
        {
            Usuario = usuario,
            UsuarioId = usuario.Id,
            Documento = "8218004",
            Universidad = "UDI",
            CodRegistro = "UDI-2021-0042",
            NombreCompleto = usuario.Nombre,
            Carrera = "Economía",
            Semestre = 7,
            EmailInstitucional = usuario.Email,
            EstadoAcademico = estadoAcademico,
            UltimaVerificacion = DateTime.UtcNow.AddHours(-2)
        };
        return new Carnet
        {
            Correlativo = 42,
            Estudiante = estudiante,
            EstudianteId = estudiante.Id,
            Estado = estado,
            EmitidoEn = estado == EstadoCarnet.SOLICITADO ? null : DateTime.UtcNow.AddMonths(-1),
            VenceEn = estado == EstadoCarnet.SOLICITADO ? null : DateTime.UtcNow.AddMonths(5),
            Motivo = estado == EstadoCarnet.SUSPENDIDO ? "Uso indebido" : null
        };
    }
}
