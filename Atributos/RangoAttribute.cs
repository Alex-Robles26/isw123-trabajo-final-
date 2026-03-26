
using System;

namespace PeluqueriaElCojo.Atributos
{
    public class RangoAttribute : ValidacionAttribute
    {
        public double Minimo { get; }
        public double Maximo { get; }

        public RangoAttribute(double minimo, double maximo, string mensajeError = "Valor fuera de rango.")
            : base(mensajeError)
        {
            Minimo = minimo;
            Maximo = maximo;
        }

        public override bool EsValido(object valor)
        {
            if (valor == null) return true; // Si es nulo, Requerido se encarga

            double numero = Convert.ToDouble(valor);
            return numero >= Minimo && numero <= Maximo;
        }
    }
}