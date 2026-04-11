using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using PeluqueriaElCojo.Modelos;

namespace PeluqueriaElCojo.Datos
{
    public class ClienteRepository
    {
        private Cliente ConvertirFila(SqlDataReader reader)
        {
            Cliente c = new Cliente();
            typeof(Cliente).GetProperty("Id").SetValue(c, Convert.ToInt32(reader["Id"]));
            c.Nombre = reader["Nombre"].ToString();
            c.Telefono = reader["Telefono"].ToString();
            c.Tipo = (TipoCliente)Convert.ToInt32(reader["Tipo"]);

            // CORRECCIÓN: Leemos de SQL "Visitas", pero lo metemos en "CantidadVisitas" de C#
            typeof(Cliente).GetProperty("CantidadVisitas").SetValue(c, Convert.ToInt32(reader["Visitas"]));
            return c;
        }

        public List<Cliente> ObtenerTodos()
        {
            List<Cliente> lista = new List<Cliente>();
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Clientes WHERE Activo = 1 ORDER BY Nombre", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) lista.Add(ConvertirFila(reader));
                }
            }
            return lista;
        }

        public void Insertar(Cliente c)
        {
            string sql = "INSERT INTO Clientes (Nombre, Telefono, Tipo, Visitas) VALUES (@Nombre, @Telefono, @Tipo, @Visitas)";
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                    cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
                    cmd.Parameters.AddWithValue("@Tipo", (int)c.Tipo);

                    // CORRECCIÓN: Usamos c.CantidadVisitas de tu modelo C#
                    cmd.Parameters.AddWithValue("@Visitas", c.CantidadVisitas);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Actualizar(Cliente c)
        {
            string sql = "UPDATE Clientes SET Visitas = @Visitas WHERE Id = @Id";
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", c.Id);

                    // CORRECCIÓN: Usamos c.CantidadVisitas de tu modelo C#
                    cmd.Parameters.AddWithValue("@Visitas", c.CantidadVisitas);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}