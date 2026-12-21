namespace PasajeU.Client.Servicios;

public class ApiException(int codigo, string mensaje) : Exception(mensaje)
{
    public int Codigo { get; } = codigo;
}
