using PasajeU.Shared.Enums;

namespace PasajeU.Server.Entidades;

public class Usuario
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public Rol Rol { get; set; }
    public bool Activo { get; set; } = true;
    public string? Linea { get; set; }
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
    public Estudiante? Estudiante { get; set; }
}
