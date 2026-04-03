using System;

namespace PeluqueriaElCojo.Modelos
{
    // Esta es la clase padre que las demás no encuentran
    public abstract class Servicio : IFacturable
    {
        private decimal precioBase;

        public decimal PrecioBase
        {
            get { return precioBase; }
            set
            {
                if (value < 0) throw new ArgumentException("El precio no puede ser negativo.");
                precioBase = value;
            }
        }

        public string NombreServicio { get; set; }
        public int DuracionMinutos { get; set; }

        public virtual decimal CalcularPrecio()
        {
            return PrecioBase;
        }

        public virtual string GenerarLineaRecibo()
        {
            return string.Format("{0} - RD${1}", NombreServicio, CalcularPrecio());
        }
    }
}