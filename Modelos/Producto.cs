using System;
using PeluqueriaElCojo.Atributos;

namespace PeluqueriaElCojo.Modelos
{
    // CONCEPTO: IEquatable<T> e ICloneable (Valen 2.0 puntos)
    public class Producto : IEquatable<Producto>, ICloneable, IFacturable
    {

        public int Id { get; set; }
        [Requerido("El código del producto es obligatorio.")]
        public string Codigo { get; set; }

        [Requerido("El nombre del producto no puede estar vacío.")]
        public string Nombre { get; set; }

        [Requerido("La categoría es obligatoria.")]
        public string Categoria { get; set; }

        [Rango(0, 100000, "El precio no puede ser negativo.")]
        public decimal Precio { get; set; }

        [Rango(0, 100000, "El costo no puede ser negativo.")]
        public decimal Costo { get; set; }

        [Rango(0, 10000, "El stock no puede ser negativo.")]
        public int Stock { get; set; }

        [Rango(0, 1000, "El stock mínimo no puede ser negativo.")]
        public int StockMinimo { get; set; }

        // --- MÉTODOS DEL MÓDULO DE INVENTARIO ---

        public decimal CalcularGanancia()
        {
            return Precio - Costo;
        }

        public bool EsStockBajo()
        {
            return Stock <= StockMinimo;
        }

        // --- CONCEPTO: IEquatable<T> (Evitar duplicados) ---

        public bool Equals(Producto otro)
        {
            if (otro == null) return false;

            // Comparamos por código ignorando mayúsculas y minúsculas
            return string.Equals(this.Codigo, otro.Codigo, StringComparison.OrdinalIgnoreCase);
        }

        // Siempre que se sobrescribe Equals(T), se debe sobrescribir Equals(object) y GetHashCode()
        public override bool Equals(object obj)
        {
            return Equals(obj as Producto);
        }

        public override int GetHashCode()
        {
            return (Codigo != null ? Codigo.ToLower().GetHashCode() : 0);
        }

        // --- CONCEPTO: ICloneable (Duplicar registros) ---

        public object Clone()
        {
            // MemberwiseClone crea una copia exacta del objeto en memoria
            return this.MemberwiseClone();
        }

        // --- CONCEPTO: IFacturable (Para venderlo en la peluquería) ---

        public decimal CalcularPrecio()
        {
            return Precio;
        }

        public string GenerarLineaRecibo()
        {
            return string.Format("{0} (Producto) - RD${1}", Nombre, Precio);
        }
    }
}