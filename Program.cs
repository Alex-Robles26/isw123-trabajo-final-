using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace peluqueria_el_cojo
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // 1. Abrimos el Login
            FrmLogin login = new FrmLogin();

            // 2. Solo si el login da "OK", arrancamos el Form1 principal
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new Form1());
            }
            else
            {
                // Si el usuario cierra el login con la 'X', la app se apaga
                Application.Exit();
            }
        }
    }
}
