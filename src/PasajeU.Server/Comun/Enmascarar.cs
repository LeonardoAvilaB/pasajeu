namespace PasajeU.Server.Comun;

public static class Enmascarar
{
    public static string Correo(string email)
    {
        var arroba = email.IndexOf('@');
        if (arroba <= 1)
        {
            return email;
        }
        var usuario = email[..arroba];
        var visible = usuario.Length <= 3 ? usuario[..1] : usuario[..3];
        return $"{visible}{new string('*', Math.Max(3, usuario.Length - visible.Length))}{email[arroba..]}";
    }
}
