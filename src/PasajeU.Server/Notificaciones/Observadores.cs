using PasajeU.Server.Carnets;
using PasajeU.Server.Correo;
using PasajeU.Server.Datos;
using PasajeU.Server.Entidades;

namespace PasajeU.Server.Notificaciones;

public class NotificacionEnAppObservador(PasajeUDbContext db) : IObservadorCarnet
{
    public async Task NotificarAsync(EventoCarnet evento, CancellationToken ct)
    {
        var (titulo, mensaje) = MensajesCarnet.Para(evento);
        db.Notificaciones.Add(new Notificacion
        {
            UsuarioId = evento.UsuarioId,
            Tipo = evento.Tipo,
            Titulo = titulo,
            Mensaje = mensaje,
            Fecha = evento.Fecha
        });
        await db.SaveChangesAsync(ct);
    }
}

public class CorreoEstudianteObservador(IEnvioCorreo correo) : IObservadorCarnet
{
    public Task NotificarAsync(EventoCarnet evento, CancellationToken ct)
    {
        var (titulo, mensaje) = MensajesCarnet.Para(evento);
        return correo.EnviarAsync(evento.Email, $"PasajeU: {titulo}", $"Hola {evento.NombreEstudiante}. {mensaje}", ct);
    }
}

public class BitacoraObservador(ILogger<BitacoraObservador> logger) : IObservadorCarnet
{
    public Task NotificarAsync(EventoCarnet evento, CancellationToken ct)
    {
        logger.LogInformation("Carnet {Numero}: {De} -> {A} ({Tipo}) {Motivo}",
            evento.Numero, evento.De?.ToString() ?? "NUEVO", evento.A, evento.Tipo, evento.Motivo ?? "");
        return Task.CompletedTask;
    }
}
