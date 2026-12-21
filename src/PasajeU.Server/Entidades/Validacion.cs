namespace PasajeU.Server.Entidades;

public class Validacion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? CarnetId { get; set; }
    public Carnet? Carnet { get; set; }
    public Guid ValidadorId { get; set; }
    public Usuario Validador { get; set; } = null!;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public bool Valido { get; set; }
    public string Motivo { get; set; } = "";
    public string? Linea { get; set; }
    public bool VerificadoEnLinea { get; set; }
}
