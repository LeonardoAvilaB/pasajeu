using System.Globalization;

namespace PasajeU.Server.Configuracion;

public class OpcionesPasajeU
{
    public required string CadenaConexion { get; init; }
    public required string JwtSecret { get; init; }
    public int JwtMinutos { get; init; }
    public required string QrSecret { get; init; }
    public int QrVigenciaSegundos { get; init; }
    public string AdminNombre { get; init; } = "Administrador PasajeU";
    public string AdminEmail { get; init; } = "admin@pasajeu.bo";
    public string AdminPassword { get; init; } = "";
    public required string UniConnectUrl { get; init; }
    public required string UniConnectEmail { get; init; }
    public required string UniConnectPassword { get; init; }
    public int UniConnectTimeoutMs { get; init; }
    public int CacheAcademicaMinutos { get; init; }
    public int CarnetVigenciaMeses { get; init; }
    public int LimiteUsosDiarios { get; init; }
    public int RevalidacionMinutos { get; init; }
    public int AvisoVencimientoDias { get; init; }
    public string DemoPassword { get; init; } = "";

    public static OpcionesPasajeU Desde(IConfiguration config)
    {
        var host = Texto(config, "DB_HOST", "localhost");
        var puerto = Texto(config, "DB_PORT", "5436");
        var baseDatos = Texto(config, "DB_NAME", "pasajeu_db");
        var usuario = Texto(config, "DB_USER", "pasajeu");
        var clave = Requerido(config, "DB_PASSWORD");

        var jwt = Requerido(config, "JWT_SECRET");
        if (jwt.Length < 32)
        {
            throw new InvalidOperationException("JWT_SECRET debe tener al menos 32 caracteres");
        }

        var qr = Requerido(config, "QR_SECRET");
        if (qr.Length < 32)
        {
            throw new InvalidOperationException("QR_SECRET debe tener al menos 32 caracteres");
        }

        return new OpcionesPasajeU
        {
            CadenaConexion = $"Host={host};Port={puerto};Database={baseDatos};Username={usuario};Password={clave}",
            JwtSecret = jwt,
            JwtMinutos = Numero(config, "JWT_EXPIRES_MINUTES", 120),
            QrSecret = qr,
            QrVigenciaSegundos = Numero(config, "QR_VIGENCIA_SEGUNDOS", 300),
            AdminNombre = Texto(config, "ADMIN_NOMBRE", "Administrador PasajeU"),
            AdminEmail = Texto(config, "ADMIN_EMAIL", "admin@pasajeu.bo").ToLowerInvariant(),
            AdminPassword = Texto(config, "ADMIN_PASSWORD", ""),
            UniConnectUrl = Texto(config, "UNICONNECT_API_URL", "http://localhost/api").TrimEnd('/'),
            UniConnectEmail = Requerido(config, "UNICONNECT_EMAIL"),
            UniConnectPassword = Requerido(config, "UNICONNECT_PASSWORD"),
            UniConnectTimeoutMs = Numero(config, "UNICONNECT_TIMEOUT_MS", 8000),
            CacheAcademicaMinutos = Numero(config, "CACHE_ACADEMICA_MINUTOS", 10),
            CarnetVigenciaMeses = Numero(config, "CARNET_VIGENCIA_MESES", 6),
            LimiteUsosDiarios = Numero(config, "LIMITE_USOS_DIARIOS", 6),
            RevalidacionMinutos = Numero(config, "REVALIDACION_MINUTOS", 60),
            AvisoVencimientoDias = Numero(config, "AVISO_VENCIMIENTO_DIAS", 15),
            DemoPassword = Texto(config, "DEMO_PASSWORD", "")
        };
    }

    private static string Texto(IConfiguration config, string clave, string porDefecto)
    {
        var valor = config[clave];
        return string.IsNullOrWhiteSpace(valor) ? porDefecto : valor.Trim();
    }

    private static string Requerido(IConfiguration config, string clave)
    {
        var valor = config[clave];
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new InvalidOperationException($"Falta la variable {clave} en el archivo .env");
        }
        return valor.Trim();
    }

    private static int Numero(IConfiguration config, string clave, int porDefecto)
    {
        return int.TryParse(config[clave], NumberStyles.Integer, CultureInfo.InvariantCulture, out var valor) && valor > 0
            ? valor
            : porDefecto;
    }
}
