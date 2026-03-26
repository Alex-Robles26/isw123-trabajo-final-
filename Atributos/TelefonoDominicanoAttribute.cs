using System;
using System.Text.RegularExpressions;

namespace PeluqueriaElCojo.Atributos
{
    public class TelefonoDominicanoAttribute : ValidacionAttribute
    {
        public TelefonoDominicanoAttribute(string mensajeError = "Formato de teléfono dominicano inválido (809/829/849).")
            : base(mensajeError) { }

        public override bool EsValido(object valor)
        {
            if (valor == null || string.IsNullOrEmpty(valor.ToString())) return true;

            
            string patron = @"^(809|829|849)[ -]?\d{3}[ -]?\d{4}$";
            return Regex.IsMatch(valor.ToString(), patron);
        }
    }
}