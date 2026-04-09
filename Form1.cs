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
        private List<Empleado> listaEmpleados = new List<Empleado>();
        public Form1()
        {
            InitializeComponent();
       
        // Esto llena el ComboBox automáticamente con: Nuevo, Regular, VIP
        cmbTipoCliente.DataSource = Enum.GetValues(typeof(TipoCliente));

            // Llenamos los roles del empleado
            cmbRolEmp.Items.Add("Barbero");
            cmbRolEmp.Items.Add("Administrador");
            cmbRolEmp.SelectedIndex = 0; // Selecciona el primero por defecto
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

        private void btnGuardarEmpleado_Click(object sender, EventArgs e)
        {
            try
            {
                Empleado nuevoEmpleado = new Empleado
                {
                    Nombre = txtNombreEmp.Text,
                    Apodo = txtApodoEmp.Text,
                    Cedula = txtCedulaEmp.Text,
                    Telefono = txtTelefonoEmp.Text,
                    Rol = cmbRolEmp.SelectedItem.ToString(),
                    // Usamos decimal.Parse, por eso lo ponemos dentro de un try-catch
                    SalarioBase = string.IsNullOrWhiteSpace(txtSalarioBase.Text) ? 0 : decimal.Parse(txtSalarioBase.Text),
                    PorcentajeComision = string.IsNullOrWhiteSpace(txtComision.Text) ? 0 : decimal.Parse(txtComision.Text),
                   
                };

                // Usamos nuestro Validador
                List<string> errores = Validador.Validar(nuevoEmpleado);

                if (errores.Count > 0)
                {
                    MessageBox.Show(string.Join("\n", errores), "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    listaEmpleados.Add(nuevoEmpleado);
                    MessageBox.Show("¡Empleado guardado correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Limpiamos los campos
                    txtNombreEmp.Clear(); txtApodoEmp.Clear(); txtCedulaEmp.Clear();
                    txtTelefonoEmp.Clear(); txtSalarioBase.Clear(); txtComision.Clear();
                    

                    // Actualizamos la tabla
                    ActualizarTablaEmpleados();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, ingrese valores numéricos válidos para Salario, Comisión y Ventas.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Método auxiliar para actualizar la tabla
        private void ActualizarTablaEmpleados()
        {
            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = listaEmpleados;
        }

        private void btnRanking_Click(object sender, EventArgs e)
        {
            if (listaEmpleados.Count == 0)
            {
                MessageBox.Show("No hay empleados registrados para mostrar el ranking.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // ¡Aquí ocurre la magia del IComparable! .Sort() sabe cómo ordenarlos gracias a lo que programaste
            listaEmpleados.Sort();

            // Actualizamos la tabla para verlos ordenados
            ActualizarTablaEmpleados();

            MessageBox.Show("Empleados ordenados por ventas (Ranking del Mes).", "Ranking", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
