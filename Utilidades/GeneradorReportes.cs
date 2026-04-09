using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;

namespace PeluqueriaElCojo.Utilidades
{
    // CONCEPTO: Genéricos y StringBuilder (Valen 1.5 puntos)
    public static class GeneradorReportes
    {
        // 1. CONCEPTO: Método Genérico usando List<T>
        // Este método puede recibir una lista de Clientes, Empleados o Productos y generar un reporte automático
        public static string GenerarReporte<T>(List<T> datos, string tituloReporte)
        {
            if (datos == null || datos.Count == 0)
            {
                return "No hay datos para generar el reporte.";
            }

            // 2. CONCEPTO: Uso de StringBuilder
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine(string.Format("      REPORTE: {0}", tituloReporte.ToUpper()));
            sb.AppendLine("========================================");
            sb.AppendLine(string.Format("Fecha: {0}", DateTime.Now.ToString("dd/MM/yyyy HH:mm")));
            sb.AppendLine(string.Format("Total de registros: {0}", datos.Count));
            sb.AppendLine("----------------------------------------\n");

            // Usamos Reflection de forma básica para imprimir las propiedades de cualquier objeto sin importar qué sea
            Type tipo = typeof(T);
            PropertyInfo[] propiedades = tipo.GetProperties();

            foreach (T item in datos)
            {
                sb.AppendLine(string.Format("--- Registro de {0} ---", tipo.Name));
                foreach (PropertyInfo prop in propiedades)
                {
                    object valor = prop.GetValue(item);
                    sb.AppendLine(string.Format("{0}: {1}", prop.Name, valor != null ? valor.ToString() : "N/A"));
                }
                sb.AppendLine();
            }

            sb.AppendLine("========================================");
            sb.AppendLine("    FIN DEL REPORTE - PELUQUERÍA EL COJO");
            sb.AppendLine("========================================");

            return sb.ToString();
        }

        // Método específico para el módulo de facturación
        public static string GenerarReciboCliente(string nombreCliente, string nombreBarbero, List<Modelos.IFacturable> items, decimal descuento)
        {
            StringBuilder sb = new StringBuilder();
            decimal subtotal = 0;

            sb.AppendLine("          PELUQUERÍA EL COJO          ");
            sb.AppendLine("       Villa Mella, Santo Domingo     ");
            sb.AppendLine("--------------------------------------");
            sb.AppendLine(string.Format("Fecha: {0}", DateTime.Now.ToString("dd/MM/yyyy")));
            sb.AppendLine(string.Format("Cliente: {0}", nombreCliente));
            sb.AppendLine(string.Format("Atendido por: {0}", nombreBarbero));
            sb.AppendLine("--------------------------------------");
            sb.AppendLine("SERVICIOS Y PRODUCTOS:");

            // Polimorfismo en acción: items puede contener Degradado, Afeitado o Producto
            foreach (var item in items)
            {
                sb.AppendLine(item.GenerarLineaRecibo());
                subtotal += item.CalcularPrecio(); // Llamada polimórfica
            }

            decimal montoDescuento = subtotal * descuento;
            decimal subtotalConDescuento = subtotal - montoDescuento;
            decimal itbis = subtotalConDescuento * 0.18m; // Cálculo del ITBIS al 18%
            decimal total = subtotalConDescuento + itbis;

            sb.AppendLine("--------------------------------------");
            sb.AppendLine(string.Format("Subtotal:       RD${0:0.00}", subtotal));

            if (descuento > 0)
            {
                sb.AppendLine(string.Format("Descuento:     -RD${0:0.00}", montoDescuento));
            }

            sb.AppendLine(string.Format("ITBIS (18%):    RD${0:0.00}", itbis));
            sb.AppendLine("--------------------------------------");
            sb.AppendLine(string.Format("TOTAL A PAGAR:  RD${0:0.00}", total));
            sb.AppendLine("======================================");
            sb.AppendLine("      ¡Gracias por su visita!         ");

            return sb.ToString();
        }
    }
}