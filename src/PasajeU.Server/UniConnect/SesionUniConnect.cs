namespace PasajeU.Server.UniConnect;

public class SesionUniConnect
{
    public SemaphoreSlim Candado { get; } = new(1, 1);
    public string? Token { get; private set; }
    public DateTime ExpiraEn { get; private set; }

    public bool Vigente => Token is not null && DateTime.UtcNow < ExpiraEn.AddSeconds(-60);

    public void Guardar(string token, int segundos)
    {
        Token = token;
        ExpiraEn = DateTime.UtcNow.AddSeconds(segundos);
    }

    public void Invalidar() => Token = null;
}
