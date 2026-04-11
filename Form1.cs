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
using PeluqueriaElCojo.Datos;

namespace peluqueria_el_cojo
{
    public partial class Form1 : Form
    {
        // 1. REPOSITORIOS PARA LA BASE DE DATOS 
        private ClienteRepository _clienteRepo;
        private EmpleadoRepository _empleadoRepo;
        private ProductoRepository _productoRepo;

        // 2. NUESTRAS LISTAS EN MEMORIA 
        private List<Cliente> listaClientes = new List<Cliente>();
        private List<Empleado> listaEmpleados = new List<Empleado>();
        private List<Producto> listaProductos = new List<Producto>();

        // 3. VARIABLES PARA FACTURACIÓN
        private List<IFacturable> carritoCompras = new List<IFacturable>();
        private List<Servicio> catalogoServicios = new List<Servicio>();

        public Form1()
        {
            InitializeComponent();

            AplicarPrivilegios();
            _clienteRepo = new ClienteRepository();
            _empleadoRepo = new EmpleadoRepository();
            _productoRepo = new ProductoRepository();

            // Llenamos los combos de la interfaz (como ya lo teníamos)
            cmbTipoCliente.DataSource = Enum.GetValues(typeof(TipoCliente));
            cmbRolEmp.Items.Add("Barbero");
            cmbRolEmp.Items.Add("Administrador");
            cmbRolEmp.SelectedIndex = 0;

            // Catálogo de servicios fijos
            catalogoServicios.Add(new CorteNormal { PrecioBase = 400 });
            catalogoServicios.Add(new Degradado { PrecioBase = 400, Nivel = 2 });
            catalogoServicios.Add(new Afeitado { PrecioBase = 250, ConToallaCaliente = true });
            catalogoServicios.Add(new CorteCejas { PrecioBase = 150 });
            cmbServicios.DataSource = catalogoServicios;
            cmbServicios.DisplayMember = "NombreServicio";

            // 👇 PROBAMOS LA CONEXIÓN Y CARGAMOS LOS DATOS
            ProbarConexion();
            CargarDatosDesdeBD();
        }
        private void ProbarConexion()
        {
            // Aquí llamamos a la clase estática Conexion.cs que creaste en la carpeta Datos
            string mensaje;
            if (!Conexion.ProbarConexion(out mensaje))
            {
                // Si la cadena de conexión está mal, saldrá un error aquí
                MessageBox.Show(mensaje, "Error de Conexión a SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatosDesdeBD()
        {
            // 1. Le pedimos a los repositorios que vayan a SQL y nos traigan todo
            listaClientes = _clienteRepo.ObtenerTodos();
            listaEmpleados = _empleadoRepo.ObtenerTodos();
            listaProductos = _productoRepo.ObtenerTodos();

            // 2. Metemos esos datos en las tablitas visuales (DataGridViews)
            dgvClientes.DataSource = null; dgvClientes.DataSource = listaClientes;
            dgvEmpleados.DataSource = null; dgvEmpleados.DataSource = listaEmpleados;
            dgvProductos.DataSource = null; dgvProductos.DataSource = listaProductos;

            // 3. Actualizamos los combos de la pestaña de facturación
            ActualizarCombosFacturacion();
        }

        private void AplicarPrivilegios()
        {
            var usuario = PeluqueriaElCojo.Utilidades.Sesion.UsuarioActual;
            if (usuario == null) return; // Por seguridad

            // Cambiamos el título de la ventana
            this.Text = $"Peluquería El Cojo - Usuario: {usuario.Nombre} ({usuario.Rol})";

           

            if (usuario.Rol == "Barbero")
            {
                tabInventari.TabPages.Remove(tabEmpleados);  // Oculta la pestaña Empleados
                tabInventari.TabPages.Remove(tabInventario);  // Oculta la pestaña Inventario

                // Lo forzamos a facturar solo a su nombre para que no robe comisiones
                cmbBarberoFac.Text = usuario.Nombre;
                cmbBarberoFac.Enabled = false;
                btnBackup.Visible = false; // Ocultamos el botón de backup
            }
            else if (usuario.Rol == "Recepcionista")
            {
                tabInventari.TabPages.Remove(tabEmpleados); // Solo ocultamos Empleados
                btnBackup.Visible = false;
            }
            // Si es Administrador, no hacemos nada, lo ve todo.
        }
        private void ActualizarCombosFacturacion()
        {
            cmbClienteFac.DataSource = null; cmbClienteFac.DataSource = listaClientes; cmbClienteFac.DisplayMember = "Nombre";
            cmbBarberoFac.DataSource = null; cmbBarberoFac.DataSource = listaEmpleados; cmbBarberoFac.DisplayMember = "Nombre";
            cmbProductos.DataSource = null; cmbProductos.DataSource = listaProductos; cmbProductos.DisplayMember = "Nombre";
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

                ActualizarCombosFacturacion();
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
                    VentasMes = string.IsNullOrWhiteSpace(txtVentasMes.Text) ? 0 : decimal.Parse(txtVentasMes.Text)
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
                    txtVentasMes.Clear();

                    // Actualizamos la tabla
                    ActualizarTablaEmpleados();
                    ActualizarCombosFacturacion();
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

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardarProducto_Click(object sender, EventArgs e)
        {
            try
            {
                Producto nuevoProducto = new Producto
                {
                    Codigo = txtCodigoProd.Text,
                    Nombre = txtNombreProd.Text,
                    Categoria = txtCategoriaProd.Text,
                    Precio = string.IsNullOrWhiteSpace(txtPrecioProd.Text) ? 0 : decimal.Parse(txtPrecioProd.Text),
                    Costo = string.IsNullOrWhiteSpace(txtCostoProd.Text) ? 0 : decimal.Parse(txtCostoProd.Text),
                    Stock = string.IsNullOrWhiteSpace(txtStockProd.Text) ? 0 : int.Parse(txtStockProd.Text),
                    StockMinimo = string.IsNullOrWhiteSpace(txtStockMinProd.Text) ? 0 : int.Parse(txtStockMinProd.Text)
                };

                // Validamos con Reflection
                List<string> errores = Validador.Validar(nuevoProducto);
                if (errores.Count > 0)
                {
                    MessageBox.Show(string.Join("\n", errores), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // --- MAGIA DE IEquatable<T> ---
                // El método .Contains() internamente llama al método Equals() que programaste en Producto.cs
                // Así evitamos que se guarden dos productos con el mismo código.
                if (listaProductos.Contains(nuevoProducto))
                {
                    MessageBox.Show("¡Error! Ya existe un producto registrado con el código: " + nuevoProducto.Codigo, "Duplicado detectado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                listaProductos.Add(nuevoProducto);

                // Verificamos si el stock está bajo como pide el requerimiento
                if (nuevoProducto.EsStockBajo())
                {
                    MessageBox.Show("¡Atención! El producto se guardó, pero su stock actual está por debajo del mínimo.", "Alerta de Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("¡Producto guardado correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Limpiamos los campos
                txtCodigoProd.Clear(); txtNombreProd.Clear(); txtCategoriaProd.Clear();
                txtPrecioProd.Clear(); txtCostoProd.Clear(); txtStockProd.Clear(); txtStockMinProd.Clear();

                ActualizarTablaProductos();
            }
            catch (FormatException)
            {
                MessageBox.Show("Ingrese números válidos para Precios y Stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private void ActualizarTablaProductos()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = listaProductos;
        }

        private void btnDuplicarProducto_Click(object sender, EventArgs e)
        {
            // Verificamos que haya seleccionado algo en la tabla
            if (dgvProductos.CurrentRow == null || dgvProductos.CurrentRow.Index < 0)
            {
                MessageBox.Show("Seleccione un producto de la tabla para duplicarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Obtenemos el producto seleccionado
            Producto productoOriginal = (Producto)dgvProductos.CurrentRow.DataBoundItem;

            // --- MAGIA DE ICloneable ---
            // Clonamos el objeto exactamente en memoria
            Producto productoClonado = (Producto)productoOriginal.Clone();

            // Le cambiamos el código un poco para que no choque con el IEquatable
            productoClonado.Codigo = productoOriginal.Codigo + "-COPIA";
            productoClonado.Nombre = "Copia de " + productoOriginal.Nombre;

            listaProductos.Add(productoClonado);
            ActualizarTablaProductos();

            MessageBox.Show("¡Producto duplicado correctamente usando ICloneable!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAgregarServicio_Click(object sender, EventArgs e)
        {
            if (cmbServicios.SelectedItem != null)
            {
                Servicio servicioSeleccionado = (Servicio)cmbServicios.SelectedItem;
                carritoCompras.Add(servicioSeleccionado); // IFacturable en acción
                lbxFactura.Items.Add(servicioSeleccionado.GenerarLineaRecibo());
            }
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (cmbProductos.SelectedItem != null)
            {
                Producto productoSeleccionado = (Producto)cmbProductos.SelectedItem;

                if (productoSeleccionado.Stock <= 0)
                {
                    MessageBox.Show("No hay stock disponible de este producto.", "Sin Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                carritoCompras.Add(productoSeleccionado); // IFacturable en acción
                lbxFactura.Items.Add(productoSeleccionado.GenerarLineaRecibo());

                // Descontamos 1 del inventario
                productoSeleccionado.Stock -= 1;
                ActualizarTablaProductos();
            }
        }

        private void btnGenerarFactura_Click(object sender, EventArgs e)
        {
            if (cmbClienteFac.SelectedItem == null || cmbBarberoFac.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un Cliente y un Barbero.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (carritoCompras.Count == 0)
            {
                MessageBox.Show("Agregue al menos un servicio o producto a la factura.", "Carrito vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cliente cliente = (Cliente)cmbClienteFac.SelectedItem;
            Empleado barbero = (Empleado)cmbBarberoFac.SelectedItem;

            // --- ESTA ES LA LÍNEA QUE CAMBIAMOS ---
            // Ahora llama al método exacto que tienes en tu clase GeneradorReportes
            string reciboTextual = GeneradorReportes.GenerarReciboCliente(cliente.Nombre, barbero.Nombre, carritoCompras, cliente.ObtenerPorcentajeDescuento());

            // Lo mostramos en la pantalla (en la caja de texto grande)
            txtReciboFinal.Text = reciboTextual;

            // Le sumamos las ventas al barbero para su ranking
            decimal totalVentaBarbero = 0;
            foreach (var item in carritoCompras) totalVentaBarbero += item.CalcularPrecio();
            barbero.VentasMes += totalVentaBarbero;

            // Le sumamos una visita al cliente (para fidelidad)
            cliente.CantidadVisitas += 1;

            MessageBox.Show("¡Factura generada con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpiamos el carrito para el siguiente cliente
            carritoCompras.Clear();
            lbxFactura.Items.Clear();
            ActualizarTablaEmpleados(); // Para que se vea la nueva venta del barbero
        
    }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Backup SQL Server (*.bak)|*.bak";
            dialog.FileName = $"Backup_Peluqueria_{DateTime.Now:yyyyMMdd_HHmm}.bak";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string ruta = dialog.FileName;
                    string sql = $"BACKUP DATABASE PeluqueriaElCojo TO DISK = '{ruta}'";

                    // Usamos nuestra clase de conexión
                    using (System.Data.SqlClient.SqlConnection conn = PeluqueriaElCojo.Datos.Conexion.ObtenerConexion())
                    {
                        conn.Open();
                        using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Backup completado con éxito en:\n" + ruta, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al generar backup. Intente guardar en el Disco C: o Documentos.\nError: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
