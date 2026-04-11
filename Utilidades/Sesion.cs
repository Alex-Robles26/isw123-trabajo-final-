
using PeluqueriaElCojo.Modelos;

namespace PeluqueriaElCojo.Utilidades
{
    public static class Sesion
    {
        // Aquí se guardará al usuario que pase exitosamente por el FrmLogin
        public static Empleado UsuarioActual { get; set; }
    }
}