namespace PasajeU.Server.Entidades;

public class RegistroPendiente
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Documento { get; set; } = "";
    public string Universidad { get; set; } = "";
    public string CodigoHash { get; set; } = "";
    public DateTime ExpiraEn { get; set; }
    public int Intentos { get; set; }
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
}
