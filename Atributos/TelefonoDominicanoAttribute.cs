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

            // Regex simple para formatos dominicanos: 809-000-0000 o 8090000000
            string patron = @"^(809|829|849)[ -]?\d{3}[ -]?\d{4}$";
            return Regex.IsMatch(valor.ToString(), patron);
        }
    }
}