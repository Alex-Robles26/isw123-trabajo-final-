using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using PeluqueriaElCojo.Modelos;

namespace PeluqueriaElCojo.Datos
{
    public class EmpleadoRepository
    {
        // --- AYUDANTE ---
        private Empleado ConvertirFila(SqlDataReader reader)
        {
            Empleado e = new Empleado();
            typeof(Empleado).GetProperty("Id").SetValue(e, Convert.ToInt32(reader["Id"]));
            e.Nombre = reader["Nombre"].ToString();
            e.Apodo = reader["Apodo"] == DBNull.Value ? "" : reader["Apodo"].ToString();
            e.Cedula = reader["Cedula"].ToString();
            e.Telefono = reader["Telefono"] == DBNull.Value ? "" : reader["Telefono"].ToString();

            // TRADUCTOR DE ROL (De SQL a C#)
            int rolBD = Convert.ToInt32(reader["Rol"]);
            if (rolBD == 0) e.Rol = "Barbero";
            else if (rolBD == 1) e.Rol = "Recepcionista";
            else e.Rol = "Administrador";

            e.SalarioBase = Convert.ToDecimal(reader["SalarioBase"]);
            e.PorcentajeComision = Convert.ToDecimal(reader["PorcentajeComision"]);
            e.VentasMes = Convert.ToDecimal(reader["VentasMes"]);
            e.Clave = reader["Clave"].ToString(); // ¡Punto extra!
            return e;
        }

        public List<Empleado> ObtenerTodos()
        {
            List<Empleado> lista = new List<Empleado>();
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Empleados WHERE Activo = 1 ORDER BY Nombre", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) lista.Add(ConvertirFila(reader));
                }
            }
            return lista;
        }

        public void Insertar(Empleado emp)
        {
            string sql = "INSERT INTO Empleados (Nombre, Apodo, Cedula, Telefono, Rol, SalarioBase, PorcentajeComision, Clave) " +
                         "VALUES (@Nombre, @Apodo, @Cedula, @Telefono, @Rol, @Salario, @Comision, '1234')";
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    // TRADUCTOR DE ROL (De C# a SQL)
                    int rolBD = 0; // Por defecto Barbero
                    if (emp.Rol == "Recepcionista") rolBD = 1;
                    else if (emp.Rol == "Administrador") rolBD = 2;

                    cmd.Parameters.AddWithValue("@Nombre", emp.Nombre);
                    cmd.Parameters.AddWithValue("@Apodo", string.IsNullOrEmpty(emp.Apodo) ? (object)DBNull.Value : emp.Apodo);
                    cmd.Parameters.AddWithValue("@Cedula", emp.Cedula);
                    cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrEmpty(emp.Telefono) ? (object)DBNull.Value : emp.Telefono);

                    cmd.Parameters.AddWithValue("@Rol", rolBD); // Guardamos el número en BD

                    cmd.Parameters.AddWithValue("@Salario", emp.SalarioBase);
                    cmd.Parameters.AddWithValue("@Comision", emp.PorcentajeComision);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarVentas(int empleadoId, decimal monto)
        {
            string sql = "UPDATE Empleados SET VentasMes = VentasMes + @Monto WHERE Id = @Id";
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", empleadoId);
                    cmd.Parameters.AddWithValue("@Monto", monto);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ==========================================
        // PUNTOS EXTRA: EL LOGIN
        // ==========================================
        public Empleado ValidarLogin(string cedula, string clave)
        {
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Empleados WHERE Cedula = @Cedula AND Clave = @Clave AND Activo = 1", conn))
                {
                    cmd.Parameters.AddWithValue("@Cedula", cedula);
                    cmd.Parameters.AddWithValue("@Clave", clave);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) return ConvertirFila(reader);
                    }
                }
            }
            return null; // Credenciales incorrectas
        }
    }
}