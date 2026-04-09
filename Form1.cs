using PeluqueriaElCojo.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PeluqueriaElCojo.Utilidades;

namespace peluqueria_el_cojo
{
    public partial class Form1 : Form
    {
        // Esta lista es nuestra "base de datos" temporal en memoria
        private List<Cliente> listaClientes = new List<Cliente>();
        public Form1()
        {
            InitializeComponent();
       
        // Esto llena el ComboBox automáticamente con: Nuevo, Regular, VIP
        cmbTipoCliente.DataSource = Enum.GetValues(typeof(TipoCliente));
        }

        private void btnGuardarCliente_Click(object sender, EventArgs e)
        {
            // 1. Armamos el cliente con lo que escribiste en la pantalla
            Cliente nuevoCliente = new Cliente
            {
                Nombre = txtNombre.Text,
                Telefono = txtTelefono.Text,
                Tipo = (TipoCliente)cmbTipoCliente.SelectedItem,
                CantidadVisitas = 0
            };

            // 2. Usamos nuestro Validador con Reflection que hicimos antes
            List<string> errores = Validador.Validar(nuevoCliente);

            if (errores.Count > 0)
            {
                // Si el nombre está vacío o el teléfono está mal, salta la alerta
                MessageBox.Show(string.Join("\n", errores), "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // Si todo está bien, lo guardamos y limpiamos las cajas de texto
                listaClientes.Add(nuevoCliente);
                MessageBox.Show("¡Cliente guardado correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNombre.Clear();
                txtTelefono.Clear();

                // Le decimos a la tabla que se limpie y vuelva a cargar la lista
                dgvClientes.DataSource = null;
                dgvClientes.DataSource = listaClientes;
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
