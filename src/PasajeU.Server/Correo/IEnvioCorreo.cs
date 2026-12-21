namespace PasajeU.Server.Correo;

public interface IEnvioCorreo
{
    Task EnviarAsync(string destinatario, string asunto, string cuerpo, CancellationToken ct = default);
}
