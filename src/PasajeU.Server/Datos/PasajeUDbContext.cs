using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using PasajeU.Server.Entidades;

namespace PasajeU.Server.Datos;

public class PasajeUDbContext(DbContextOptions<PasajeUDbContext> opciones) : DbContext(opciones)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Carnet> Carnets => Set<Carnet>();
    public DbSet<HistorialCarnet> HistorialCarnets => Set<HistorialCarnet>();
    public DbSet<Validacion> Validaciones => Set<Validacion>();
    public DbSet<Notificacion> Notificaciones => Set<Notificacion>();
    public DbSet<RegistroPendiente> RegistrosPendientes => Set<RegistroPendiente>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.HasSequence<int>("correlativo_carnet").StartsAt(1);

        modelo.Entity<Usuario>(e =>
        {
            e.ToTable("usuarios");
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Nombre).HasMaxLength(150);
            e.Property(u => u.Email).HasMaxLength(150);
            e.Property(u => u.Rol).HasConversion<string>().HasMaxLength(20);
            e.Property(u => u.Linea).HasMaxLength(60);
        });

        modelo.Entity<Estudiante>(e =>
        {
            e.ToTable("estudiantes");
            e.HasIndex(x => new { x.Universidad, x.CodRegistro }).IsUnique();
            e.HasIndex(x => x.Documento);
            e.HasOne(x => x.Usuario).WithOne(u => u.Estudiante).HasForeignKey<Estudiante>(x => x.UsuarioId);
            e.Property(x => x.Documento).HasMaxLength(20);
            e.Property(x => x.Universidad).HasMaxLength(10);
            e.Property(x => x.CodRegistro).HasMaxLength(40);
            e.Property(x => x.NombreCompleto).HasMaxLength(150);
            e.Property(x => x.Carrera).HasMaxLength(150);
            e.Property(x => x.EmailInstitucional).HasMaxLength(150);
            e.Property(x => x.EstadoAcademico).HasMaxLength(20);
        });

        modelo.Entity<Carnet>(e =>
        {
            e.ToTable("carnets");
            e.Property(c => c.Correlativo).HasDefaultValueSql("nextval('correlativo_carnet')");
            e.HasIndex(c => c.Correlativo).IsUnique();
            e.HasIndex(c => c.Estado);
            e.Property(c => c.Estado).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.Motivo).HasMaxLength(300);
            e.Property(c => c.FotoTipo).HasMaxLength(40);
            e.HasOne(c => c.Estudiante).WithMany(x => x.Carnets).HasForeignKey(c => c.EstudianteId);
            e.HasMany(c => c.Historial).WithOne().HasForeignKey(h => h.CarnetId);
        });

        modelo.Entity<HistorialCarnet>(e =>
        {
            e.ToTable("historial_carnets");
            e.Property(h => h.De).HasConversion<string>().HasMaxLength(20);
            e.Property(h => h.A).HasConversion<string>().HasMaxLength(20);
            e.Property(h => h.Motivo).HasMaxLength(300);
            e.Property(h => h.Actor).HasMaxLength(150);
        });

        modelo.Entity<Validacion>(e =>
        {
            e.ToTable("validaciones");
            e.HasIndex(v => v.Fecha);
            e.HasIndex(v => new { v.CarnetId, v.Fecha });
            e.Property(v => v.Motivo).HasMaxLength(40);
            e.Property(v => v.Linea).HasMaxLength(60);
            e.HasOne(v => v.Carnet).WithMany().HasForeignKey(v => v.CarnetId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(v => v.Validador).WithMany().HasForeignKey(v => v.ValidadorId);
        });

        modelo.Entity<Notificacion>(e =>
        {
            e.ToTable("notificaciones");
            e.HasIndex(n => new { n.UsuarioId, n.Fecha });
            e.Property(n => n.Tipo).HasConversion<string>().HasMaxLength(30);
            e.Property(n => n.Titulo).HasMaxLength(120);
            e.Property(n => n.Mensaje).HasMaxLength(500);
        });

        modelo.Entity<RegistroPendiente>(e =>
        {
            e.ToTable("registros_pendientes");
            e.HasIndex(r => new { r.Documento, r.Universidad }).IsUnique();
            e.Property(r => r.Documento).HasMaxLength(20);
            e.Property(r => r.Universidad).HasMaxLength(10);
            e.Property(r => r.CodigoHash).HasMaxLength(100);
        });

        foreach (var entidad in modelo.Model.GetEntityTypes())
        {
            if (entidad.FindProperty("Id") is { } id)
            {
                id.ValueGenerated = ValueGenerated.Never;
            }
        }
    }
}
