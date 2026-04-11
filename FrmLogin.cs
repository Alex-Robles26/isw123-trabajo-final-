using PeluqueriaElCojo.Datos;
using PeluqueriaElCojo.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace peluqueria_el_cojo
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            EmpleadoRepository repo = new EmpleadoRepository();

            // Validamos contra SQL Server
            var usuario = repo.ValidarLogin(txtCedula.Text, txtClave.Text);

            if (usuario != null)
            {
                // ¡Login exitoso! Lo guardamos en la sesión global
                Sesion.UsuarioActual = usuario;

                MessageBox.Show($"¡Bienvenido {usuario.Nombre}!", "Acceso Concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Le decimos al programa que todo salió bien y cerramos esta ventanita
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Cédula o clave incorrecta.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
