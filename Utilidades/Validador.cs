using System;
using System.Collections.Generic;
using System.Reflection;
using PeluqueriaElCojo.Atributos;

namespace PeluqueriaElCojo.Utilidades
{
    public static class Validador
    {
        public static List<string> Validar(object objeto)
        {
            List<string> errores = new List<string>();
            if (objeto == null) return errores;

            Type tipo = objeto.GetType();
            foreach (PropertyInfo propiedad in tipo.GetProperties())
            {
                object[] atributos = propiedad.GetCustomAttributes(typeof(ValidacionAttribute), true);
                foreach (object atributo in atributos)
                {
                    ValidacionAttribute validacion = (ValidacionAttribute)atributo;
                    object valor = propiedad.GetValue(objeto);

                    if (!validacion.EsValido(valor))
                    {
                        errores.Add(string.Format("Campo '{0}': {1}", propiedad.Name, validacion.MensajeError));
                    }
                }
            }
            return errores;
        }
    }
}
//Sincronizando