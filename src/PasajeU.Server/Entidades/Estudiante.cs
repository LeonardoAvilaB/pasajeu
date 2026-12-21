namespace PasajeU.Server.Entidades;

public class Estudiante
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public string Documento { get; set; } = "";
    public string Universidad { get; set; } = "";
    public string CodRegistro { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public string Carrera { get; set; } = "";
    public int Semestre { get; set; }
    public string EmailInstitucional { get; set; } = "";
    public string? EstadoAcademico { get; set; }
    public DateTime? UltimaVerificacion { get; set; }
    public List<Carnet> Carnets { get; set; } = [];
}
