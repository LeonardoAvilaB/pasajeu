namespace PasajeU.Server.Validaciones;

public static class MotivosValidacion
{
    public const string Valido = "VALIDO";
    public const string QrInvalido = "QR_INVALIDO";
    public const string QrExpirado = "QR_EXPIRADO";
    public const string QrReemplazado = "QR_REEMPLAZADO";
    public const string CarnetNoEncontrado = "CARNET_NO_ENCONTRADO";
    public const string CarnetVencido = "CARNET_VENCIDO";
    public const string CarnetSuspendido = "CARNET_SUSPENDIDO";
    public const string CarnetNoActivo = "CARNET_NO_ACTIVO";
    public const string InscripcionInactiva = "INSCRIPCION_INACTIVA";
    public const string InscripcionNoEncontrada = "INSCRIPCION_NO_ENCONTRADA";
    public const string SinVerificacion = "SIN_VERIFICACION";
    public const string LimiteDiario = "LIMITE_DIARIO";

    public static readonly IReadOnlyDictionary<string, string> Etiquetas = new Dictionary<string, string>
    {
        [Valido] = "Válido",
        [QrInvalido] = "QR inválido",
        [QrExpirado] = "QR expirado",
        [QrReemplazado] = "QR reemplazado",
        [CarnetNoEncontrado] = "Carnet inexistente",
        [CarnetVencido] = "Carnet vencido",
        [CarnetSuspendido] = "Carnet suspendido",
        [CarnetNoActivo] = "Carnet no activo",
        [InscripcionInactiva] = "No está ACTIVO en UniConnect",
        [InscripcionNoEncontrada] = "No figura en UniConnect",
        [SinVerificacion] = "UniConnect sin respuesta",
        [LimiteDiario] = "Límite diario alcanzado"
    };

    public static string Etiqueta(string motivo) => Etiquetas.TryGetValue(motivo, out var texto) ? texto : motivo;
}
