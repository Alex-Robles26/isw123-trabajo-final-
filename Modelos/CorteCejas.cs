using System;

namespace PeluqueriaElCojo.Modelos
{
    public class CorteCejas : Servicio
    {
        public CorteCejas()
        {
            NombreServicio = "Corte de Cejas";
        }

        public override decimal CalcularPrecio()
        {
            // El corte de cejas es un servicio directo sin recargos
            return PrecioBase;
        }
    }
}