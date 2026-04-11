using System;
using System.Data.SqlClient;

namespace PeluqueriaElCojo.Datos
{
    public static class Conexion
    {
        // Asegúrate de que el Server coincida con tu SQL Server (ej. .\SQLEXPRESS)
        private static readonly string _cadenaConexion = @"Server=.;Database=PeluqueriaElCojo;Trusted_Connection=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }

        public static bool ProbarConexion(out string mensaje)
        {
            try
            {
                using (SqlConnection conn = ObtenerConexion())
                {
                    conn.Open();
                    mensaje = "✅ Conexión exitosa a la Base de Datos.";
                    return true;
                }
            }
            catch (Exception ex)
            {
                mensaje = "❌ Error de conexión: " + ex.Message;
                return false;
            }
        }
    }
}