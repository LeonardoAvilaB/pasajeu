using PasajeU.Server.Carnets;
using PasajeU.Server.Entidades;
using PasajeU.Server.UniConnect;

namespace PasajeU.Server.Validaciones.Cadena;

public class ContextoValidacion(string token, DateTime ahora)
{
    public string Token { get; } = token;
    public DateTime Ahora { get; } = ahora;
    public TokenQr? DatosToken { get; set; }
    public Carnet? Carnet { get; set; }
    public InfoAcademica? Academico { get; set; }
    public bool VerificadoEnLinea { get; set; } = true;
    public int UsosHoy { get; set; }
    public List<string> Advertencias { get; } = [];
    public List<EventoCarnet> Eventos { get; } = [];
    public bool Rechazado { get; private set; }
    public string? Motivo { get; private set; }
    public string? Mensaje { get; private set; }

    public void Rechazar(string motivo, string mensaje)
    {
        Rechazado = true;
        Motivo = motivo;
        Mensaje = mensaje;
    }
}
