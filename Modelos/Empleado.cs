using System;
using PeluqueriaElCojo.Atributos;

namespace PeluqueriaElCojo.Modelos
{
    // CONCEPTO: IComparable<T> para ranking de ventas
    public class Empleado : IComparable<Empleado>
    {
        public string Clave { get; set; }
        public int Id { get; set; }
        [Requerido("El nombre del barbero es obligatorio.")]
        public string Nombre { get; set; }

        [Requerido("El apodo es obligatorio para el sistema.")]
        public string Apodo { get; set; }

        [Requerido("Debe ingresar la cédula del empleado.")]
        public string Cedula { get; set; }

        [TelefonoDominicano]
        public string Telefono { get; set; }

        public string Rol { get; set; } // Ej: Barbero, Administrador

        [Rango(0, 200000, "El salario base debe ser un número positivo.")]
        public decimal SalarioBase { get; set; }

        [Rango(0, 100, "La comisión debe estar entre 0 y 100.")]
        public decimal PorcentajeComision { get; set; }

        public decimal VentasMes { get; set; }

        public decimal CalcularSalarioTotal()
        {
            // La "m" asegura que se trate como decimal en C#
            decimal comisiones = VentasMes * (PorcentajeComision / 100m);
            return SalarioBase + comisiones;
        }

        public int CompareTo(Empleado otroEmpleado)
        {
            if (otroEmpleado == null) return 1;
            // Orden descendente (de mayor a menor ventas)
            return otroEmpleado.VentasMes.CompareTo(this.VentasMes);
        }
    }
}