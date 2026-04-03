using System;

namespace PeluqueriaElCojo.Modelos
{
    public class Afeitado : Servicio
    {
        public bool ConToallaCaliente { get; set; }

        public Afeitado()
        {
            NombreServicio = "Afeitado";
        }

        public override decimal CalcularPrecio()
        {
            decimal precioFinal = PrecioBase;

            if (ConToallaCaliente)
            {
                precioFinal += 50m; // Se suman RD$50 como pide el requerimiento
            }

            return precioFinal;
        }

        public override string GenerarLineaRecibo()
        {
            string extra = ConToallaCaliente ? " (Con Toalla Caliente)" : string.Empty;
            return string.Format("{0}{1} - RD${2}", NombreServicio, extra, CalcularPrecio());
        }
    }
}