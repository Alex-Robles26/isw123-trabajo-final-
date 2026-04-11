using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using PeluqueriaElCojo.Modelos;

namespace PeluqueriaElCojo.Datos
{
    public class ProductoRepository
    {
        // --- AYUDANTE ---
        private Producto ConvertirFila(SqlDataReader reader)
        {
            Producto p = new Producto();
            typeof(Producto).GetProperty("Id").SetValue(p, Convert.ToInt32(reader["Id"]));
            p.Codigo = reader["Codigo"].ToString();
            p.Nombre = reader["Nombre"].ToString();

            // TRADUCTOR DE CATEGORÍA (De SQL a C#)
            int catBD = Convert.ToInt32(reader["Categoria"]);
            if (catBD == 0) p.Categoria = "Fijadores / Gel";
            else if (catBD == 1) p.Categoria = "Shampoo";
            else if (catBD == 2) p.Categoria = "Cuidado de Barba";
            else p.Categoria = "General";

            p.Precio = Convert.ToDecimal(reader["Precio"]);
            p.Costo = Convert.ToDecimal(reader["Costo"]);
            p.Stock = Convert.ToInt32(reader["Stock"]);
            p.StockMinimo = Convert.ToInt32(reader["StockMinimo"]);
            return p;
        }

        public List<Producto> ObtenerTodos()
        {
            List<Producto> lista = new List<Producto>();
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Productos WHERE Activo = 1 ORDER BY Nombre", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) lista.Add(ConvertirFila(reader));
                }
            }
            return lista;
        }

        public void Insertar(Producto p)
        {
            string sql = "INSERT INTO Productos (Codigo, Nombre, Categoria, Precio, Costo, Stock, StockMinimo) " +
                         "VALUES (@Codigo, @Nombre, @Categoria, @Precio, @Costo, @Stock, @StockMinimo)";
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    // TRADUCTOR DE CATEGORÍA (De C# a SQL)
                    int catBD = 6; // Categoría 6 es "Otros/General" en el script del profesor
                    if (!string.IsNullOrEmpty(p.Categoria))
                    {
                        string catStr = p.Categoria.ToLower();
                        if (catStr.Contains("gel") || catStr.Contains("pelo")) catBD = 0;
                        else if (catStr.Contains("shampoo")) catBD = 1;
                        else if (catStr.Contains("barba") || catStr.Contains("aceite")) catBD = 2;
                    }

                    cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
                    cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                    cmd.Parameters.AddWithValue("@Categoria", catBD); // Guardamos como número para que SQL esté feliz
                    cmd.Parameters.AddWithValue("@Precio", p.Precio);
                    cmd.Parameters.AddWithValue("@Costo", p.Costo);
                    cmd.Parameters.AddWithValue("@Stock", p.Stock);
                    cmd.Parameters.AddWithValue("@StockMinimo", p.StockMinimo);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}