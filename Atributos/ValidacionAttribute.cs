using System;

namespace PeluqueriaElCojo.Atributos
{
    // Esta clase sirve como base para todos nuestros atributos de validación
    [AttributeUsage(AttributeTargets.Property)]
    public abstract class ValidacionAttribute : Attribute
    {
        public string MensajeError { get; set; }

        protected ValidacionAttribute(string mensajeError)
        {
            MensajeError = mensajeError;
        }

        // Método que cada atributo implementará con su propia lógica
        public abstract bool EsValido(object valor);
    }
}