namespace PasajeU.Server.Correo;

public class CorreoConsola(ILogger<CorreoConsola> logger) : IEnvioCorreo
{
    public Task EnviarAsync(string destinatario, string asunto, string cuerpo, CancellationToken ct = default)
    {
        logger.LogInformation("""

            ===== CORREO (simulado) =====
            Para:    {Destinatario}
            Asunto:  {Asunto}
            {Cuerpo}
            =============================
            """, destinatario, asunto, cuerpo);
        return Task.CompletedTask;
    }
}
