using System;

namespace PeluqueriaElCojo.Modelos
{
    public class CorteNormal : Servicio
    {
        public CorteNormal()
        {
            NombreServicio = "Corte Normal";
        }

        public override decimal CalcularPrecio()
        {
            // El corte normal no tiene recargos, devuelve el precio base directo
            return PrecioBase;
        }
    }
}