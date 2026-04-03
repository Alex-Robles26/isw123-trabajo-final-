using System;

namespace PeluqueriaElCojo.Modelos
{
    public class Degradado : Servicio
    {
        private int nivel = 1; // Valor por defecto

        public int Nivel
        {
            get { return nivel; }
            set
            {
                if (value < 1 || value > 3)
                    throw new ArgumentException("El nivel del degradado debe ser entre 1 y 3.");
                nivel = value;
            }
        }

        public Degradado()
        {
            NombreServicio = "Corte Degradado";
        }

        public override decimal CalcularPrecio()
        {
            // Lógica: Nivel 1 no tiene recargo. Nivel 2 suma RD$50. Nivel 3 suma RD$100.
            decimal recargo = (Nivel - 1) * 50m;
            return PrecioBase + recargo;
        }

        public override string GenerarLineaRecibo()
        {
            return string.Format("{0} (Nivel {1}) - RD${2}", NombreServicio, Nivel, CalcularPrecio());
        }
    }
}