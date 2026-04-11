using System;
using PeluqueriaElCojo.Atributos;

namespace PeluqueriaElCojo.Modelos
{
    public class Cliente
    {
        public int Id { get; set; }

        [Requerido("El nombre del cliente es obligatorio.")]
        public string Nombre { get; set; }

        [TelefonoDominicano("El formato del teléfono no es válido. Use un número de RD.")]
        public string Telefono { get; set; }

        public TipoCliente Tipo { get; set; }

        [Rango(0, 10000, "La cantidad de visitas no puede ser negativa.")]
        public int CantidadVisitas { get; set; }

        // Método para calcular descuento según las reglas del negocio
        public decimal ObtenerPorcentajeDescuento()
        {
            switch (Tipo)
            {
                case TipoCliente.VIP:
                    return 0.15m; // 15% de descuento
                case TipoCliente.Regular:
                    return 0.05m; // 5% de descuento
                case TipoCliente.Nuevo:
                default:
                    return 0.0m;  // 0% de descuento
            }
        }
    }
}