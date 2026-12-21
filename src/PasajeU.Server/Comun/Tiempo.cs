namespace PasajeU.Server.Comun;

public static class Tiempo
{
    public static readonly TimeSpan DesfaseBolivia = TimeSpan.FromHours(-4);

    public static DateTime Ahora() => DateTime.UtcNow;

    public static DateTime ALocal(DateTime utc) => DateTime.SpecifyKind(utc + DesfaseBolivia, DateTimeKind.Unspecified);

    public static DateTime InicioDelDiaUtc(DateTime utc)
    {
        var local = ALocal(utc).Date;
        return DateTime.SpecifyKind(local - DesfaseBolivia, DateTimeKind.Utc);
    }

    public static DateOnly FechaLocal(DateTime utc) => DateOnly.FromDateTime(ALocal(utc));
}
