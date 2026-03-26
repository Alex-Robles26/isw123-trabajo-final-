
using System;

namespace PeluqueriaElCojo.Atributos
{
    public class RequeridoAttribute : ValidacionAttribute
    {
        public RequeridoAttribute(string mensajeError = "Este campo es obligatorio.")
            : base(mensajeError) { }

        public override bool EsValido(object valor)
        {
            if (valor == null) return false;
            if (valor is string texto) return !string.IsNullOrWhiteSpace(texto);
            return true;
        }
    }
}