namespace peluqueria_el_cojo
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabInventari = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvClientes = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.btnGuardarCliente = new System.Windows.Forms.Button();
            this.cmbTipoCliente = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.tabEmpleados = new System.Windows.Forms.TabPage();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtVentasMes = new System.Windows.Forms.TextBox();
            this.cmbRolEmp = new System.Windows.Forms.ComboBox();
            this.dgvEmpleados = new System.Windows.Forms.DataGridView();
            this.btnRanking = new System.Windows.Forms.Button();
            this.btnGuardarEmpleado = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtComision = new System.Windows.Forms.TextBox();
            this.txtSalarioBase = new System.Windows.Forms.TextBox();
            this.txtTelefonoEmp = new System.Windows.Forms.TextBox();
            this.txtCedulaEmp = new System.Windows.Forms.TextBox();
            this.txtApodoEmp = new System.Windows.Forms.TextBox();
            this.txtNombreEmp = new System.Windows.Forms.TextBox();
            this.tabInventario = new System.Windows.Forms.TabPage();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.btnDuplicarProducto = new System.Windows.Forms.Button();
            this.btnGuardarProducto = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.txtStockMinProd = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.txtStockProd = new System.Windows.Forms.TextBox();
            this.txtCostoProd = new System.Windows.Forms.TextBox();
            this.txtPrecioProd = new System.Windows.Forms.TextBox();
            this.txtCategoriaProd = new System.Windows.Forms.TextBox();
            this.txtNombreProd = new System.Windows.Forms.TextBox();
            this.txtCodigoProd = new System.Windows.Forms.TextBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.label22 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.txtReciboFinal = new System.Windows.Forms.TextBox();
            this.btnGenerarFactura = new System.Windows.Forms.Button();
            this.lbxFactura = new System.Windows.Forms.ListBox();
            this.btnAgregarProducto = new System.Windows.Forms.Button();
            this.btnAgregarServicio = new System.Windows.Forms.Button();
            this.cmbProductos = new System.Windows.Forms.ComboBox();
            this.cmbServicios = new System.Windows.Forms.ComboBox();
            this.cmbBarberoFac = new System.Windows.Forms.ComboBox();
            this.cmbClienteFac = new System.Windows.Forms.ComboBox();
            this.btnBackup = new System.Windows.Forms.Button();
            this.tabInventari.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.tabEmpleados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).BeginInit();
            this.tabInventario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabInventari
            // 
            this.tabInventari.Controls.Add(this.tabPage1);
            this.tabInventari.Controls.Add(this.tabEmpleados);
            this.tabInventari.Controls.Add(this.tabInventario);
            this.tabInventari.Controls.Add(this.tabPage4);
            this.tabInventari.Location = new System.Drawing.Point(12, 12);
            this.tabInventari.Name = "tabInventari";
            this.tabInventari.SelectedIndex = 0;
            this.tabInventari.Size = new System.Drawing.Size(776, 426);
            this.tabInventari.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvClientes);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.btnGuardarCliente);
            this.tabPage1.Controls.Add(this.cmbTipoCliente);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.txtTelefono);
            this.tabPage1.Controls.Add(this.txtNombre);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(768, 397);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Clientes";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvClientes
            // 
            this.dgvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClientes.Location = new System.Drawing.Point(337, 56);
            this.dgvClientes.Name = "dgvClientes";
            this.dgvClientes.RowHeadersWidth = 51;
            this.dgvClientes.RowTemplate.Height = 24;
            this.dgvClientes.Size = new System.Drawing.Size(240, 150);
            this.dgvClientes.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(42, 147);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Tipo Cliente";
            // 
            // btnGuardarCliente
            // 
            this.btnGuardarCliente.Location = new System.Drawing.Point(116, 202);
            this.btnGuardarCliente.Name = "btnGuardarCliente";
            this.btnGuardarCliente.Size = new System.Drawing.Size(143, 56);
            this.btnGuardarCliente.TabIndex = 5;
            this.btnGuardarCliente.Text = "Guardar Cliente";
            this.btnGuardarCliente.UseVisualStyleBackColor = true;
            this.btnGuardarCliente.Click += new System.EventHandler(this.btnGuardarCliente_Click);
            // 
            // cmbTipoCliente
            // 
            this.cmbTipoCliente.FormattingEnabled = true;
            this.cmbTipoCliente.Location = new System.Drawing.Point(127, 144);
            this.cmbTipoCliente.Name = "cmbTipoCliente";
            this.cmbTipoCliente.Size = new System.Drawing.Size(132, 24);
            this.cmbTipoCliente.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(42, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Telefono";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(42, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Nombre";
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(127, 96);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(132, 22);
            this.txtTelefono.TabIndex = 1;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(127, 56);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(132, 22);
            this.txtNombre.TabIndex = 0;
            // 
            // tabEmpleados
            // 
            this.tabEmpleados.Controls.Add(this.btnBackup);
            this.tabEmpleados.Controls.Add(this.label11);
            this.tabEmpleados.Controls.Add(this.label10);
            this.tabEmpleados.Controls.Add(this.txtVentasMes);
            this.tabEmpleados.Controls.Add(this.cmbRolEmp);
            this.tabEmpleados.Controls.Add(this.dgvEmpleados);
            this.tabEmpleados.Controls.Add(this.btnRanking);
            this.tabEmpleados.Controls.Add(this.btnGuardarEmpleado);
            this.tabEmpleados.Controls.Add(this.label9);
            this.tabEmpleados.Controls.Add(this.label8);
            this.tabEmpleados.Controls.Add(this.label7);
            this.tabEmpleados.Controls.Add(this.label6);
            this.tabEmpleados.Controls.Add(this.label5);
            this.tabEmpleados.Controls.Add(this.label4);
            this.tabEmpleados.Controls.Add(this.txtComision);
            this.tabEmpleados.Controls.Add(this.txtSalarioBase);
            this.tabEmpleados.Controls.Add(this.txtTelefonoEmp);
            this.tabEmpleados.Controls.Add(this.txtCedulaEmp);
            this.tabEmpleados.Controls.Add(this.txtApodoEmp);
            this.tabEmpleados.Controls.Add(this.txtNombreEmp);
            this.tabEmpleados.Location = new System.Drawing.Point(4, 25);
            this.tabEmpleados.Name = "tabEmpleados";
            this.tabEmpleados.Padding = new System.Windows.Forms.Padding(3);
            this.tabEmpleados.Size = new System.Drawing.Size(768, 397);
            this.tabEmpleados.TabIndex = 1;
            this.tabEmpleados.Text = "Empleados";
            this.tabEmpleados.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(56, 281);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(78, 16);
            this.label11.TabIndex = 18;
            this.label11.Text = "Ventas Mes";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(56, 281);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(0, 16);
            this.label10.TabIndex = 17;
            // 
            // txtVentasMes
            // 
            this.txtVentasMes.Location = new System.Drawing.Point(158, 281);
            this.txtVentasMes.Name = "txtVentasMes";
            this.txtVentasMes.Size = new System.Drawing.Size(100, 22);
            this.txtVentasMes.TabIndex = 16;
            // 
            // cmbRolEmp
            // 
            this.cmbRolEmp.FormattingEnabled = true;
            this.cmbRolEmp.Location = new System.Drawing.Point(363, 30);
            this.cmbRolEmp.Name = "cmbRolEmp";
            this.cmbRolEmp.Size = new System.Drawing.Size(185, 24);
            this.cmbRolEmp.TabIndex = 15;
            this.cmbRolEmp.Text = "RolEmp";
            // 
            // dgvEmpleados
            // 
            this.dgvEmpleados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmpleados.Location = new System.Drawing.Point(327, 80);
            this.dgvEmpleados.Name = "dgvEmpleados";
            this.dgvEmpleados.RowHeadersWidth = 51;
            this.dgvEmpleados.RowTemplate.Height = 24;
            this.dgvEmpleados.Size = new System.Drawing.Size(415, 239);
            this.dgvEmpleados.TabIndex = 14;
            // 
            // btnRanking
            // 
            this.btnRanking.Location = new System.Drawing.Point(198, 309);
            this.btnRanking.Name = "btnRanking";
            this.btnRanking.Size = new System.Drawing.Size(110, 51);
            this.btnRanking.TabIndex = 13;
            this.btnRanking.Text = "Mostrar Ranking";
            this.btnRanking.UseVisualStyleBackColor = true;
            this.btnRanking.Click += new System.EventHandler(this.btnRanking_Click);
            // 
            // btnGuardarEmpleado
            // 
            this.btnGuardarEmpleado.Location = new System.Drawing.Point(75, 310);
            this.btnGuardarEmpleado.Name = "btnGuardarEmpleado";
            this.btnGuardarEmpleado.Size = new System.Drawing.Size(117, 50);
            this.btnGuardarEmpleado.TabIndex = 12;
            this.btnGuardarEmpleado.Text = "Guardar Empleado";
            this.btnGuardarEmpleado.UseVisualStyleBackColor = true;
            this.btnGuardarEmpleado.Click += new System.EventHandler(this.btnGuardarEmpleado_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(56, 235);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(63, 16);
            this.label9.TabIndex = 11;
            this.label9.Text = "Comision";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(52, 193);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(82, 16);
            this.label8.TabIndex = 10;
            this.label8.Text = "SalarioBase";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(52, 156);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 16);
            this.label7.TabIndex = 9;
            this.label7.Text = "TelefonoEmp";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(52, 108);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 16);
            this.label6.TabIndex = 8;
            this.label6.Text = "CedulaEmp";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(52, 65);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "ApodoEmp";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(50, 33);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "NombreEmp";
            // 
            // txtComision
            // 
            this.txtComision.Location = new System.Drawing.Point(158, 235);
            this.txtComision.Name = "txtComision";
            this.txtComision.Size = new System.Drawing.Size(100, 22);
            this.txtComision.TabIndex = 5;
            // 
            // txtSalarioBase
            // 
            this.txtSalarioBase.Location = new System.Drawing.Point(158, 193);
            this.txtSalarioBase.Name = "txtSalarioBase";
            this.txtSalarioBase.Size = new System.Drawing.Size(100, 22);
            this.txtSalarioBase.TabIndex = 4;
            // 
            // txtTelefonoEmp
            // 
            this.txtTelefonoEmp.Location = new System.Drawing.Point(158, 153);
            this.txtTelefonoEmp.Name = "txtTelefonoEmp";
            this.txtTelefonoEmp.Size = new System.Drawing.Size(100, 22);
            this.txtTelefonoEmp.TabIndex = 3;
            // 
            // txtCedulaEmp
            // 
            this.txtCedulaEmp.Location = new System.Drawing.Point(158, 108);
            this.txtCedulaEmp.Name = "txtCedulaEmp";
            this.txtCedulaEmp.Size = new System.Drawing.Size(100, 22);
            this.txtCedulaEmp.TabIndex = 2;
            // 
            // txtApodoEmp
            // 
            this.txtApodoEmp.Location = new System.Drawing.Point(158, 62);
            this.txtApodoEmp.Name = "txtApodoEmp";
            this.txtApodoEmp.Size = new System.Drawing.Size(100, 22);
            this.txtApodoEmp.TabIndex = 1;
            // 
            // txtNombreEmp
            // 
            this.txtNombreEmp.Location = new System.Drawing.Point(158, 33);
            this.txtNombreEmp.Name = "txtNombreEmp";
            this.txtNombreEmp.Size = new System.Drawing.Size(100, 22);
            this.txtNombreEmp.TabIndex = 0;
            // 
            // tabInventario
            // 
            this.tabInventario.Controls.Add(this.dgvProductos);
            this.tabInventario.Controls.Add(this.btnDuplicarProducto);
            this.tabInventario.Controls.Add(this.btnGuardarProducto);
            this.tabInventario.Controls.Add(this.label12);
            this.tabInventario.Controls.Add(this.txtStockMinProd);
            this.tabInventario.Controls.Add(this.label13);
            this.tabInventario.Controls.Add(this.label14);
            this.tabInventario.Controls.Add(this.label15);
            this.tabInventario.Controls.Add(this.label16);
            this.tabInventario.Controls.Add(this.label17);
            this.tabInventario.Controls.Add(this.label18);
            this.tabInventario.Controls.Add(this.txtStockProd);
            this.tabInventario.Controls.Add(this.txtCostoProd);
            this.tabInventario.Controls.Add(this.txtPrecioProd);
            this.tabInventario.Controls.Add(this.txtCategoriaProd);
            this.tabInventario.Controls.Add(this.txtNombreProd);
            this.tabInventario.Controls.Add(this.txtCodigoProd);
            this.tabInventario.Location = new System.Drawing.Point(4, 25);
            this.tabInventario.Name = "tabInventario";
            this.tabInventario.Size = new System.Drawing.Size(768, 397);
            this.tabInventario.TabIndex = 2;
            this.tabInventario.Text = "Inventario";
            this.tabInventario.UseVisualStyleBackColor = true;
            // 
            // dgvProductos
            // 
            this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductos.Location = new System.Drawing.Point(303, 58);
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.RowHeadersWidth = 51;
            this.dgvProductos.RowTemplate.Height = 24;
            this.dgvProductos.Size = new System.Drawing.Size(415, 239);
            this.dgvProductos.TabIndex = 35;
            // 
            // btnDuplicarProducto
            // 
            this.btnDuplicarProducto.Location = new System.Drawing.Point(161, 328);
            this.btnDuplicarProducto.Name = "btnDuplicarProducto";
            this.btnDuplicarProducto.Size = new System.Drawing.Size(110, 51);
            this.btnDuplicarProducto.TabIndex = 34;
            this.btnDuplicarProducto.Text = "Duplicar Producto Seleccionado";
            this.btnDuplicarProducto.UseVisualStyleBackColor = true;
            this.btnDuplicarProducto.Click += new System.EventHandler(this.btnDuplicarProducto_Click);
            // 
            // btnGuardarProducto
            // 
            this.btnGuardarProducto.Location = new System.Drawing.Point(38, 329);
            this.btnGuardarProducto.Name = "btnGuardarProducto";
            this.btnGuardarProducto.Size = new System.Drawing.Size(117, 50);
            this.btnGuardarProducto.TabIndex = 33;
            this.btnGuardarProducto.Text = "Guardar Producto";
            this.btnGuardarProducto.UseVisualStyleBackColor = true;
            this.btnGuardarProducto.Click += new System.EventHandler(this.btnGuardarProducto_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(49, 289);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(91, 16);
            this.label12.TabIndex = 32;
            this.label12.Text = "StockMinProd";
            // 
            // txtStockMinProd
            // 
            this.txtStockMinProd.Location = new System.Drawing.Point(151, 289);
            this.txtStockMinProd.Name = "txtStockMinProd";
            this.txtStockMinProd.Size = new System.Drawing.Size(100, 22);
            this.txtStockMinProd.TabIndex = 31;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(49, 243);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(70, 16);
            this.label13.TabIndex = 30;
            this.label13.Text = "StockProd";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(45, 201);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(71, 16);
            this.label14.TabIndex = 29;
            this.label14.Text = "CostoProd";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(45, 164);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(75, 16);
            this.label15.TabIndex = 28;
            this.label15.Text = "PrecioProd";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(45, 116);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(95, 16);
            this.label16.TabIndex = 27;
            this.label16.Text = "CategoriaProd";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(45, 73);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(85, 16);
            this.label17.TabIndex = 26;
            this.label17.Text = "NombreProd";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(43, 41);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(80, 16);
            this.label18.TabIndex = 25;
            this.label18.Text = "CodigoProd";
            // 
            // txtStockProd
            // 
            this.txtStockProd.Location = new System.Drawing.Point(151, 243);
            this.txtStockProd.Name = "txtStockProd";
            this.txtStockProd.Size = new System.Drawing.Size(100, 22);
            this.txtStockProd.TabIndex = 24;
            // 
            // txtCostoProd
            // 
            this.txtCostoProd.Location = new System.Drawing.Point(151, 201);
            this.txtCostoProd.Name = "txtCostoProd";
            this.txtCostoProd.Size = new System.Drawing.Size(100, 22);
            this.txtCostoProd.TabIndex = 23;
            // 
            // txtPrecioProd
            // 
            this.txtPrecioProd.Location = new System.Drawing.Point(151, 161);
            this.txtPrecioProd.Name = "txtPrecioProd";
            this.txtPrecioProd.Size = new System.Drawing.Size(100, 22);
            this.txtPrecioProd.TabIndex = 22;
            // 
            // txtCategoriaProd
            // 
            this.txtCategoriaProd.Location = new System.Drawing.Point(151, 116);
            this.txtCategoriaProd.Name = "txtCategoriaProd";
            this.txtCategoriaProd.Size = new System.Drawing.Size(100, 22);
            this.txtCategoriaProd.TabIndex = 21;
            // 
            // txtNombreProd
            // 
            this.txtNombreProd.Location = new System.Drawing.Point(151, 70);
            this.txtNombreProd.Name = "txtNombreProd";
            this.txtNombreProd.Size = new System.Drawing.Size(100, 22);
            this.txtNombreProd.TabIndex = 20;
            // 
            // txtCodigoProd
            // 
            this.txtCodigoProd.Location = new System.Drawing.Point(151, 41);
            this.txtCodigoProd.Name = "txtCodigoProd";
            this.txtCodigoProd.Size = new System.Drawing.Size(100, 22);
            this.txtCodigoProd.TabIndex = 19;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.label22);
            this.tabPage4.Controls.Add(this.label21);
            this.tabPage4.Controls.Add(this.label20);
            this.tabPage4.Controls.Add(this.label19);
            this.tabPage4.Controls.Add(this.txtReciboFinal);
            this.tabPage4.Controls.Add(this.btnGenerarFactura);
            this.tabPage4.Controls.Add(this.lbxFactura);
            this.tabPage4.Controls.Add(this.btnAgregarProducto);
            this.tabPage4.Controls.Add(this.btnAgregarServicio);
            this.tabPage4.Controls.Add(this.cmbProductos);
            this.tabPage4.Controls.Add(this.cmbServicios);
            this.tabPage4.Controls.Add(this.cmbBarberoFac);
            this.tabPage4.Controls.Add(this.cmbClienteFac);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(768, 397);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Facturación";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(6, 147);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(68, 16);
            this.label22.TabIndex = 12;
            this.label22.Text = "Productos";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(11, 87);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(63, 16);
            this.label21.TabIndex = 11;
            this.label21.Text = "Servicios";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(24, 47);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(56, 16);
            this.label20.TabIndex = 10;
            this.label20.Text = "Barbero";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(21, 17);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(48, 16);
            this.label19.TabIndex = 9;
            this.label19.Text = "Cliente";
            // 
            // txtReciboFinal
            // 
            this.txtReciboFinal.Location = new System.Drawing.Point(336, 17);
            this.txtReciboFinal.Multiline = true;
            this.txtReciboFinal.Name = "txtReciboFinal";
            this.txtReciboFinal.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReciboFinal.Size = new System.Drawing.Size(418, 378);
            this.txtReciboFinal.TabIndex = 8;
            // 
            // btnGenerarFactura
            // 
            this.btnGenerarFactura.Location = new System.Drawing.Point(39, 334);
            this.btnGenerarFactura.Name = "btnGenerarFactura";
            this.btnGenerarFactura.Size = new System.Drawing.Size(121, 50);
            this.btnGenerarFactura.TabIndex = 7;
            this.btnGenerarFactura.Text = "Generar Factura";
            this.btnGenerarFactura.UseVisualStyleBackColor = true;
            this.btnGenerarFactura.Click += new System.EventHandler(this.btnGenerarFactura_Click);
            // 
            // lbxFactura
            // 
            this.lbxFactura.FormattingEnabled = true;
            this.lbxFactura.ItemHeight = 16;
            this.lbxFactura.Location = new System.Drawing.Point(14, 204);
            this.lbxFactura.Name = "lbxFactura";
            this.lbxFactura.Size = new System.Drawing.Size(273, 100);
            this.lbxFactura.TabIndex = 6;
            // 
            // btnAgregarProducto
            // 
            this.btnAgregarProducto.Location = new System.Drawing.Point(80, 175);
            this.btnAgregarProducto.Name = "btnAgregarProducto";
            this.btnAgregarProducto.Size = new System.Drawing.Size(121, 23);
            this.btnAgregarProducto.TabIndex = 5;
            this.btnAgregarProducto.Text = "Agregar Producto";
            this.btnAgregarProducto.UseVisualStyleBackColor = true;
            this.btnAgregarProducto.Click += new System.EventHandler(this.btnAgregarProducto_Click);
            // 
            // btnAgregarServicio
            // 
            this.btnAgregarServicio.Location = new System.Drawing.Point(80, 115);
            this.btnAgregarServicio.Name = "btnAgregarServicio";
            this.btnAgregarServicio.Size = new System.Drawing.Size(121, 23);
            this.btnAgregarServicio.TabIndex = 4;
            this.btnAgregarServicio.Text = "Agregar Servicio";
            this.btnAgregarServicio.UseVisualStyleBackColor = true;
            this.btnAgregarServicio.Click += new System.EventHandler(this.btnAgregarServicio_Click);
            // 
            // cmbProductos
            // 
            this.cmbProductos.FormattingEnabled = true;
            this.cmbProductos.Location = new System.Drawing.Point(80, 144);
            this.cmbProductos.Name = "cmbProductos";
            this.cmbProductos.Size = new System.Drawing.Size(121, 24);
            this.cmbProductos.TabIndex = 3;
            // 
            // cmbServicios
            // 
            this.cmbServicios.FormattingEnabled = true;
            this.cmbServicios.Location = new System.Drawing.Point(80, 84);
            this.cmbServicios.Name = "cmbServicios";
            this.cmbServicios.Size = new System.Drawing.Size(121, 24);
            this.cmbServicios.TabIndex = 2;
            // 
            // cmbBarberoFac
            // 
            this.cmbBarberoFac.FormattingEnabled = true;
            this.cmbBarberoFac.Location = new System.Drawing.Point(80, 47);
            this.cmbBarberoFac.Name = "cmbBarberoFac";
            this.cmbBarberoFac.Size = new System.Drawing.Size(121, 24);
            this.cmbBarberoFac.TabIndex = 1;
            // 
            // cmbClienteFac
            // 
            this.cmbClienteFac.FormattingEnabled = true;
            this.cmbClienteFac.Location = new System.Drawing.Point(80, 17);
            this.cmbClienteFac.Name = "cmbClienteFac";
            this.cmbClienteFac.Size = new System.Drawing.Size(121, 24);
            this.cmbClienteFac.TabIndex = 0;
            // 
            // btnBackup
            // 
            this.btnBackup.Location = new System.Drawing.Point(617, 26);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(107, 23);
            this.btnBackup.TabIndex = 19;
            this.btnBackup.Text = "Hacer Backup";
            this.btnBackup.UseVisualStyleBackColor = true;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabInventari);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.tabInventari.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.tabEmpleados.ResumeLayout(false);
            this.tabEmpleados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).EndInit();
            this.tabInventario.ResumeLayout(false);
            this.tabInventario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabInventari;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabEmpleados;
        private System.Windows.Forms.TabPage tabInventario;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnGuardarCliente;
        private System.Windows.Forms.ComboBox cmbTipoCliente;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.DataGridView dgvClientes;
        private System.Windows.Forms.Button btnRanking;
        private System.Windows.Forms.Button btnGuardarEmpleado;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtComision;
        private System.Windows.Forms.TextBox txtSalarioBase;
        private System.Windows.Forms.TextBox txtTelefonoEmp;
        private System.Windows.Forms.TextBox txtCedulaEmp;
        private System.Windows.Forms.TextBox txtApodoEmp;
        private System.Windows.Forms.TextBox txtNombreEmp;
        private System.Windows.Forms.DataGridView dgvEmpleados;
        private System.Windows.Forms.ComboBox cmbRolEmp;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtVentasMes;
        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.Button btnDuplicarProducto;
        private System.Windows.Forms.Button btnGuardarProducto;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtStockMinProd;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtStockProd;
        private System.Windows.Forms.TextBox txtCostoProd;
        private System.Windows.Forms.TextBox txtPrecioProd;
        private System.Windows.Forms.TextBox txtCategoriaProd;
        private System.Windows.Forms.TextBox txtNombreProd;
        private System.Windows.Forms.TextBox txtCodigoProd;
        private System.Windows.Forms.Button btnAgregarProducto;
        private System.Windows.Forms.Button btnAgregarServicio;
        private System.Windows.Forms.ComboBox cmbProductos;
        private System.Windows.Forms.ComboBox cmbServicios;
        private System.Windows.Forms.ComboBox cmbBarberoFac;
        private System.Windows.Forms.ComboBox cmbClienteFac;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtReciboFinal;
        private System.Windows.Forms.Button btnGenerarFactura;
        private System.Windows.Forms.ListBox lbxFactura;
        private System.Windows.Forms.Button btnBackup;
    }
}

