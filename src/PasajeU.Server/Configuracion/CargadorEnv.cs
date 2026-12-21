namespace PasajeU.Server.Configuracion;

public static class CargadorEnv
{
    public static string? Cargar()
    {
        var archivo = Buscar(Directory.GetCurrentDirectory()) ?? Buscar(AppContext.BaseDirectory);
        if (archivo is null)
        {
            return null;
        }

        foreach (var linea in File.ReadAllLines(archivo))
        {
            var texto = linea.Trim();
            if (texto.Length == 0 || texto.StartsWith('#'))
            {
                continue;
            }

            var separador = texto.IndexOf('=');
            if (separador <= 0)
            {
                continue;
            }

            var clave = texto[..separador].Trim();
            var valor = texto[(separador + 1)..].Trim().Trim('"');
            if (Environment.GetEnvironmentVariable(clave) is null)
            {
                Environment.SetEnvironmentVariable(clave, valor);
            }
        }

        return archivo;
    }

    private static string? Buscar(string inicio)
    {
        var carpeta = new DirectoryInfo(inicio);
        while (carpeta is not null)
        {
            var ruta = Path.Combine(carpeta.FullName, ".env");
            if (File.Exists(ruta))
            {
                return ruta;
            }
            carpeta = carpeta.Parent;
        }
        return null;
    }
}
