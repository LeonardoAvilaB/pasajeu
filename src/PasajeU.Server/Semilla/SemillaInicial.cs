using Microsoft.EntityFrameworkCore;
using PasajeU.Server.Comun;
using PasajeU.Server.Configuracion;
using PasajeU.Server.Datos;
using PasajeU.Server.Entidades;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Semilla;

public static class SemillaInicial
{
    public static async Task EjecutarAsync(IServiceProvider servicios)
    {
        using var alcance = servicios.CreateScope();
        var db = alcance.ServiceProvider.GetRequiredService<PasajeUDbContext>();
        var opciones = alcance.ServiceProvider.GetRequiredService<OpcionesPasajeU>();
        var logger = alcance.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Semilla");

        await db.Database.EnsureCreatedAsync();

        if (await db.Usuarios.AnyAsync(u => u.Email == opciones.AdminEmail))
        {
            return;
        }
        if (opciones.AdminPassword.Length < 8)
        {
            logger.LogWarning("No se creó el administrador: ADMIN_PASSWORD en .env debe tener al menos 8 caracteres");
            return;
        }

        db.Usuarios.Add(new Usuario
        {
            Nombre = opciones.AdminNombre,
            Email = opciones.AdminEmail,
            PasswordHash = Contrasenas.Hashear(opciones.AdminPassword),
            Rol = Rol.ADMIN
        });
        await db.SaveChangesAsync();
        logger.LogInformation("Administrador creado: {Email}", opciones.AdminEmail);
    }
}
