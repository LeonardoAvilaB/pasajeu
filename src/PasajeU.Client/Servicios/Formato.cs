using PasajeU.Shared.Enums;

namespace PasajeU.Client.Servicios;

public static class Formato
{
    public static string Fecha(DateTime? utc) => utc is null ? "—" : utc.Value.ToLocalTime().ToString("dd/MM/yyyy");

    public static string FechaHora(DateTime? utc) => utc is null ? "—" : utc.Value.ToLocalTime().ToString("dd/MM/yyyy HH:mm");

    public static string Hora(DateTime utc) => utc.ToLocalTime().ToString("HH:mm:ss");

    public static string Relativa(DateTime utc)
    {
        var diferencia = DateTime.UtcNow - utc;
        if (diferencia.TotalMinutes < 1) return "hace un momento";
        if (diferencia.TotalHours < 1) return $"hace {(int)diferencia.TotalMinutes} min";
        if (diferencia.TotalDays < 1) return $"hace {(int)diferencia.TotalHours} h";
        if (diferencia.TotalDays < 30) return $"hace {(int)diferencia.TotalDays} días";
        return Fecha(utc);
    }

    public static string ColorEstado(EstadoCarnet estado) => estado switch
    {
        EstadoCarnet.ACTIVO => "success",
        EstadoCarnet.SOLICITADO => "warning",
        EstadoCarnet.SUSPENDIDO => "danger",
        EstadoCarnet.VENCIDO => "secondary",
        EstadoCarnet.RECHAZADO => "dark",
        _ => "light"
    };

    public static string TextoEstado(EstadoCarnet estado) => estado switch
    {
        EstadoCarnet.ACTIVO => "Activo",
        EstadoCarnet.SOLICITADO => "En revisión",
        EstadoCarnet.SUSPENDIDO => "Suspendido",
        EstadoCarnet.VENCIDO => "Vencido",
        EstadoCarnet.RECHAZADO => "Rechazado",
        _ => estado.ToString()
    };

    public static string Motivo(string motivo) => motivo switch
    {
        "VALIDO" => "Válido",
        "QR_INVALIDO" => "QR inválido",
        "QR_EXPIRADO" => "QR expirado",
        "QR_REEMPLAZADO" => "QR reemplazado",
        "CARNET_NO_ENCONTRADO" => "Carnet inexistente",
        "CARNET_VENCIDO" => "Carnet vencido",
        "CARNET_SUSPENDIDO" => "Carnet suspendido",
        "CARNET_NO_ACTIVO" => "Carnet no activo",
        "INSCRIPCION_INACTIVA" => "No está ACTIVO en UniConnect",
        "INSCRIPCION_NO_ENCONTRADA" => "No figura en UniConnect",
        "SIN_VERIFICACION" => "UniConnect sin respuesta",
        "LIMITE_DIARIO" => "Límite diario",
        _ => motivo
    };

    public static string InicioPara(Rol rol) => rol switch
    {
        Rol.ESTUDIANTE => "mi-carnet",
        Rol.VALIDADOR => "validar",
        _ => "admin"
    };
}
