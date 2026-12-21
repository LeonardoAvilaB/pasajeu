using PasajeU.Shared.Enums;

namespace PasajeU.Server.Entidades;

public class HistorialCarnet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CarnetId { get; set; }
    public EstadoCarnet? De { get; set; }
    public EstadoCarnet A { get; set; }
    public string Motivo { get; set; } = "";
    public string Actor { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}
