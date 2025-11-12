public class UsuarioSesionService
{
    public int IdUsuario { get; set; }
    public int IdRol { get; set; }
    public string Nombre { get; set; }
    public string Correo { get; set; }

    public bool EstaAutenticado => IdUsuario > 0;

    public string Rol = string.Empty;
    public bool EsDocente => IdRol == 2; //2 es Docente
    public bool EsAdmin => IdRol == 1; // 1 es Admin
    public bool EsAlumno => IdRol == 3; //3 es Alumno

    public void Logout()
    {
        IdUsuario = 0;
        IdRol = 0;
        Nombre = null;
        Correo = null;
    }
}