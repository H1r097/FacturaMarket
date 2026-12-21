namespace ProyectoFacturaMarket.Facturacion
{
    partial class frmFacturacion
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFacturacion));
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.lblIdentificacion = new System.Windows.Forms.Label();
            this.txtIdentificacion = new System.Windows.Forms.TextBox();
            this.lblNombres = new System.Windows.Forms.Label();
            this.txtNombres = new System.Windows.Forms.TextBox();
            this.lblApellidos = new System.Windows.Forms.Label();
            this.txtApellidos = new System.Windows.Forms.TextBox();
            this.rbRuc = new System.Windows.Forms.RadioButton();
            this.rbConsumidorFinal = new System.Windows.Forms.RadioButton();
            this.btnBuscarCliente = new System.Windows.Forms.Button();
            this.grpMetodoPago = new System.Windows.Forms.GroupBox();
            this.rbEfectivo = new System.Windows.Forms.RadioButton();
            this.rbTarjeta = new System.Windows.Forms.RadioButton();
            this.grpFecha = new System.Windows.Forms.GroupBox();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.grpAcciones = new System.Windows.Forms.GroupBox();
            this.btnImprimirFactura = new System.Windows.Forms.Button();
            this.pnlResumenVenta = new System.Windows.Forms.Panel();
            this.lblResumenTitulo = new System.Windows.Forms.Label();
            this.lblResumenTotalLabel = new System.Windows.Forms.Label();
            this.lblResumenTotalValor = new System.Windows.Forms.Label();
            this.lblResumenArticulos = new System.Windows.Forms.Label();
            this.lblResumenDescuento = new System.Windows.Forms.Label();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.grpProductos = new System.Windows.Forms.GroupBox();
            this.lblBuscarProd = new System.Windows.Forms.Label();
            this.txtBuscarProducto = new System.Windows.Forms.TextBox();
            this.btnBuscarProducto = new System.Windows.Forms.Button();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.colProdNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProdCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProdStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProdPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtPrecioUnitario = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.grpDetalle = new System.Windows.Forms.GroupBox();
            this.dgvDetalle = new System.Windows.Forms.DataGridView();
            this.colDetId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chkDescuentoFrecuente = new System.Windows.Forms.CheckBox();
            this.lblInfoFrecuente = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.txtDescuento = new System.Windows.Forms.TextBox();
            this.lblIva = new System.Windows.Forms.Label();
            this.txtIva = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.panelTop.SuspendLayout();
            this.grpCliente.SuspendLayout();
            this.grpMetodoPago.SuspendLayout();
            this.grpFecha.SuspendLayout();
            this.grpAcciones.SuspendLayout();
            this.pnlResumenVenta.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.grpProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            this.grpDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.pnlResumenVenta);
            this.panelTop.Controls.Add(this.grpAcciones);
            this.panelTop.Controls.Add(this.grpFecha);
            this.panelTop.Controls.Add(this.grpMetodoPago);
            this.panelTop.Controls.Add(this.grpCliente);
            this.panelTop.Controls.Add(this.lblTitulo);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1370, 212);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(16, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(370, 29);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Punto de Venta — Nueva Factura";
            // 
            // grpCliente
            // 
            this.grpCliente.Controls.Add(this.btnBuscarCliente);
            this.grpCliente.Controls.Add(this.rbConsumidorFinal);
            this.grpCliente.Controls.Add(this.rbRuc);
            this.grpCliente.Controls.Add(this.txtApellidos);
            this.grpCliente.Controls.Add(this.lblApellidos);
            this.grpCliente.Controls.Add(this.txtNombres);
            this.grpCliente.Controls.Add(this.lblNombres);
            this.grpCliente.Controls.Add(this.txtIdentificacion);
            this.grpCliente.Controls.Add(this.lblIdentificacion);
            this.grpCliente.Location = new System.Drawing.Point(16, 48);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(566, 152);
            this.grpCliente.TabIndex = 1;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del Cliente";
            // 
            // lblIdentificacion
            // 
            this.lblIdentificacion.AutoSize = true;
            this.lblIdentificacion.Location = new System.Drawing.Point(14, 34);
            this.lblIdentificacion.Name = "lblIdentificacion";
            this.lblIdentificacion.Size = new System.Drawing.Size(102, 20);
            this.lblIdentificacion.TabIndex = 0;
            this.lblIdentificacion.Text = "Cédula / RUC:";
            // 
            // txtIdentificacion
            // 
            this.txtIdentificacion.Location = new System.Drawing.Point(142, 30);
            this.txtIdentificacion.Name = "txtIdentificacion";
            this.txtIdentificacion.Size = new System.Drawing.Size(212, 26);
            this.txtIdentificacion.TabIndex = 1;
            // 
            // lblNombres
            // 
            this.lblNombres.AutoSize = true;
            this.lblNombres.Location = new System.Drawing.Point(14, 72);
            this.lblNombres.Name = "lblNombres";
            this.lblNombres.Size = new System.Drawing.Size(77, 20);
            this.lblNombres.TabIndex = 2;
            this.lblNombres.Text = "Nombres:";
            // 
            // txtNombres
            // 
            this.txtNombres.Location = new System.Drawing.Point(142, 68);
            this.txtNombres.Name = "txtNombres";
            this.txtNombres.Size = new System.Drawing.Size(212, 26);
            this.txtNombres.TabIndex = 3;
            // 
            // lblApellidos
            // 
            this.lblApellidos.AutoSize = true;
            this.lblApellidos.Location = new System.Drawing.Point(14, 110);
            this.lblApellidos.Name = "lblApellidos";
            this.lblApellidos.Size = new System.Drawing.Size(77, 20);
            this.lblApellidos.TabIndex = 4;
            this.lblApellidos.Text = "Apellidos:";
            // 
            // txtApellidos
            // 
            this.txtApellidos.Location = new System.Drawing.Point(142, 106);
            this.txtApellidos.Name = "txtApellidos";
            this.txtApellidos.Size = new System.Drawing.Size(212, 26);
            this.txtApellidos.TabIndex = 5;
            // 
            // rbRuc
            // 
            this.rbRuc.AutoSize = true;
            this.rbRuc.Location = new System.Drawing.Point(372, 32);
            this.rbRuc.Name = "rbRuc";
            this.rbRuc.Size = new System.Drawing.Size(65, 24);
            this.rbRuc.TabIndex = 6;
            this.rbRuc.Text = "RUC";
            this.rbRuc.UseVisualStyleBackColor = true;
            // 
            // rbConsumidorFinal
            // 
            this.rbConsumidorFinal.AutoSize = true;
            this.rbConsumidorFinal.Checked = true;
            this.rbConsumidorFinal.Location = new System.Drawing.Point(372, 64);
            this.rbConsumidorFinal.Name = "rbConsumidorFinal";
            this.rbConsumidorFinal.Size = new System.Drawing.Size(156, 24);
            this.rbConsumidorFinal.TabIndex = 7;
            this.rbConsumidorFinal.TabStop = true;
            this.rbConsumidorFinal.Text = "Consumidor Final";
            this.rbConsumidorFinal.UseVisualStyleBackColor = true;
            this.rbConsumidorFinal.CheckedChanged += new System.EventHandler(this.rbConsumidorFinal_CheckedChanged);
            // 
            // btnBuscarCliente
            // 
            this.btnBuscarCliente.Image = ((System.Drawing.Image)(resources.GetObject("btnBuscarCliente.Image")));
            this.btnBuscarCliente.Location = new System.Drawing.Point(372, 96);
            this.btnBuscarCliente.Name = "btnBuscarCliente";
            this.btnBuscarCliente.Size = new System.Drawing.Size(176, 42);
            this.btnBuscarCliente.TabIndex = 8;
            this.btnBuscarCliente.Text = "  Buscar";
            this.btnBuscarCliente.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBuscarCliente.UseVisualStyleBackColor = true;
            this.btnBuscarCliente.Click += new System.EventHandler(this.btnBuscarCliente_Click);
            // 
            // grpMetodoPago
            // 
            this.grpMetodoPago.Controls.Add(this.rbTarjeta);
            this.grpMetodoPago.Controls.Add(this.rbEfectivo);
            this.grpMetodoPago.Location = new System.Drawing.Point(594, 48);
            this.grpMetodoPago.Name = "grpMetodoPago";
            this.grpMetodoPago.Size = new System.Drawing.Size(168, 152);
            this.grpMetodoPago.TabIndex = 2;
            this.grpMetodoPago.TabStop = false;
            this.grpMetodoPago.Text = "Método de Pago";
            // 
            // rbEfectivo
            // 
            this.rbEfectivo.AutoSize = true;
            this.rbEfectivo.Checked = true;
            this.rbEfectivo.Location = new System.Drawing.Point(20, 54);
            this.rbEfectivo.Name = "rbEfectivo";
            this.rbEfectivo.Size = new System.Drawing.Size(91, 24);
            this.rbEfectivo.TabIndex = 0;
            this.rbEfectivo.TabStop = true;
            this.rbEfectivo.Text = "Efectivo";
            this.rbEfectivo.UseVisualStyleBackColor = true;
            // 
            // rbTarjeta
            // 
            this.rbTarjeta.AutoSize = true;
            this.rbTarjeta.Location = new System.Drawing.Point(20, 94);
            this.rbTarjeta.Name = "rbTarjeta";
            this.rbTarjeta.Size = new System.Drawing.Size(83, 24);
            this.rbTarjeta.TabIndex = 1;
            this.rbTarjeta.Text = "Tarjeta";
            this.rbTarjeta.UseVisualStyleBackColor = true;
            // 
            // grpFecha
            // 
            this.grpFecha.Controls.Add(this.dtpFecha);
            this.grpFecha.Controls.Add(this.lblFecha);
            this.grpFecha.Location = new System.Drawing.Point(774, 48);
            this.grpFecha.Name = "grpFecha";
            this.grpFecha.Size = new System.Drawing.Size(176, 152);
            this.grpFecha.TabIndex = 3;
            this.grpFecha.TabStop = false;
            this.grpFecha.Text = "Emisión";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(16, 48);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(134, 20);
            this.lblFecha.TabIndex = 0;
            this.lblFecha.Text = "Fecha de emisión:";
            // 
            // dtpFecha
            // 
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(16, 80);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(144, 26);
            this.dtpFecha.TabIndex = 1;
            this.dtpFecha.ValueChanged += new System.EventHandler(this.dtpFecha_ValueChanged);
            // 
            // grpAcciones
            // 
            this.grpAcciones.Controls.Add(this.btnImprimirFactura);
            this.grpAcciones.Location = new System.Drawing.Point(962, 48);
            this.grpAcciones.Name = "grpAcciones";
            this.grpAcciones.Size = new System.Drawing.Size(176, 152);
            this.grpAcciones.TabIndex = 4;
            this.grpAcciones.TabStop = false;
            this.grpAcciones.Text = "Acciones";
            // 
            // btnImprimirFactura
            // 
            this.btnImprimirFactura.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimirFactura.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimirFactura.Image")));
            this.btnImprimirFactura.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnImprimirFactura.Location = new System.Drawing.Point(14, 34);
            this.btnImprimirFactura.Name = "btnImprimirFactura";
            this.btnImprimirFactura.Padding = new System.Windows.Forms.Padding(4, 6, 4, 5);
            this.btnImprimirFactura.Size = new System.Drawing.Size(148, 104);
            this.btnImprimirFactura.TabIndex = 0;
            this.btnImprimirFactura.Text = "Imprimir Factura";
            this.btnImprimirFactura.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnImprimirFactura.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnImprimirFactura.UseVisualStyleBackColor = true;
            this.btnImprimirFactura.Click += new System.EventHandler(this.btnImprimirFactura_Click);
            // 
            // pnlResumenVenta
            // 
            this.pnlResumenVenta.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlResumenVenta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(93)))), ((int)(((byte)(81)))));
            this.pnlResumenVenta.Controls.Add(this.lblResumenDescuento);
            this.pnlResumenVenta.Controls.Add(this.lblResumenArticulos);
            this.pnlResumenVenta.Controls.Add(this.lblResumenTotalValor);
            this.pnlResumenVenta.Controls.Add(this.lblResumenTotalLabel);
            this.pnlResumenVenta.Controls.Add(this.lblResumenTitulo);
            this.pnlResumenVenta.Location = new System.Drawing.Point(1150, 48);
            this.pnlResumenVenta.Name = "pnlResumenVenta";
            this.pnlResumenVenta.Size = new System.Drawing.Size(204, 152);
            this.pnlResumenVenta.TabIndex = 5;
            this.pnlResumenVenta.Tag = "NoTheme";
            // 
            // lblResumenTitulo
            // 
            this.lblResumenTitulo.AutoSize = true;
            this.lblResumenTitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumenTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(243)))), ((int)(((byte)(208)))));
            this.lblResumenTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblResumenTitulo.Name = "lblResumenTitulo";
            this.lblResumenTitulo.Size = new System.Drawing.Size(124, 15);
            this.lblResumenTitulo.TabIndex = 0;
            this.lblResumenTitulo.Text = "RESUMEN DE VENTA";
            // 
            // lblResumenTotalLabel
            // 
            this.lblResumenTotalLabel.AutoSize = true;
            this.lblResumenTotalLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumenTotalLabel.ForeColor = System.Drawing.Color.White;
            this.lblResumenTotalLabel.Location = new System.Drawing.Point(14, 34);
            this.lblResumenTotalLabel.Name = "lblResumenTotalLabel";
            this.lblResumenTotalLabel.Size = new System.Drawing.Size(96, 15);
            this.lblResumenTotalLabel.TabIndex = 1;
            this.lblResumenTotalLabel.Text = "TOTAL A PAGAR";
            // 
            // lblResumenTotalValor
            // 
            this.lblResumenTotalValor.AutoSize = true;
            this.lblResumenTotalValor.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumenTotalValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(180)))), ((int)(((byte)(0)))));
            this.lblResumenTotalValor.Location = new System.Drawing.Point(10, 52);
            this.lblResumenTotalValor.Name = "lblResumenTotalValor";
            this.lblResumenTotalValor.Size = new System.Drawing.Size(84, 36);
            this.lblResumenTotalValor.TabIndex = 2;
            this.lblResumenTotalValor.Text = "$0.00";
            // 
            // lblResumenArticulos
            // 
            this.lblResumenArticulos.AutoSize = true;
            this.lblResumenArticulos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumenArticulos.ForeColor = System.Drawing.Color.White;
            this.lblResumenArticulos.Location = new System.Drawing.Point(14, 98);
            this.lblResumenArticulos.Name = "lblResumenArticulos";
            this.lblResumenArticulos.Size = new System.Drawing.Size(124, 15);
            this.lblResumenArticulos.TabIndex = 3;
            this.lblResumenArticulos.Text = "Artículos: 0 (0 uds.)";
            // 
            // lblResumenDescuento
            // 
            this.lblResumenDescuento.AutoSize = true;
            this.lblResumenDescuento.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumenDescuento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(230)))), ((int)(((byte)(138)))));
            this.lblResumenDescuento.Location = new System.Drawing.Point(14, 122);
            this.lblResumenDescuento.Name = "lblResumenDescuento";
            this.lblResumenDescuento.Size = new System.Drawing.Size(156, 15);
            this.lblResumenDescuento.TabIndex = 4;
            this.lblResumenDescuento.Text = "Descuento frecuente: 0%";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.grpProductos, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpDetalle, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 212);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(16, 4, 16, 16);
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1370, 548);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // grpProductos
            // 
            this.grpProductos.Controls.Add(this.btnLimpiar);
            this.grpProductos.Controls.Add(this.btnQuitar);
            this.grpProductos.Controls.Add(this.btnAgregar);
            this.grpProductos.Controls.Add(this.txtPrecioUnitario);
            this.grpProductos.Controls.Add(this.lblPrecio);
            this.grpProductos.Controls.Add(this.numCantidad);
            this.grpProductos.Controls.Add(this.lblCantidad);
            this.grpProductos.Controls.Add(this.dgvProductos);
            this.grpProductos.Controls.Add(this.btnBuscarProducto);
            this.grpProductos.Controls.Add(this.txtBuscarProducto);
            this.grpProductos.Controls.Add(this.lblBuscarProd);
            this.grpProductos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpProductos.Location = new System.Drawing.Point(16, 4);
            this.grpProductos.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.grpProductos.Name = "grpProductos";
            this.grpProductos.Size = new System.Drawing.Size(1338, 258);
            this.grpProductos.TabIndex = 0;
            this.grpProductos.TabStop = false;
            this.grpProductos.Text = "Productos Disponibles";
            // 
            // lblBuscarProd
            // 
            this.lblBuscarProd.AutoSize = true;
            this.lblBuscarProd.Location = new System.Drawing.Point(16, 34);
            this.lblBuscarProd.Name = "lblBuscarProd";
            this.lblBuscarProd.Size = new System.Drawing.Size(74, 20);
            this.lblBuscarProd.TabIndex = 0;
            this.lblBuscarProd.Text = "Producto:";
            // 
            // txtBuscarProducto
            // 
            this.txtBuscarProducto.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscarProducto.Location = new System.Drawing.Point(114, 30);
            this.txtBuscarProducto.Name = "txtBuscarProducto";
            this.txtBuscarProducto.Size = new System.Drawing.Size(706, 26);
            this.txtBuscarProducto.TabIndex = 1;
            this.txtBuscarProducto.TextChanged += new System.EventHandler(this.txtBuscarProducto_TextChanged);
            // 
            // btnBuscarProducto
            // 
            this.btnBuscarProducto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscarProducto.Image = ((System.Drawing.Image)(resources.GetObject("btnBuscarProducto.Image")));
            this.btnBuscarProducto.Location = new System.Drawing.Point(832, 24);
            this.btnBuscarProducto.Name = "btnBuscarProducto";
            this.btnBuscarProducto.Size = new System.Drawing.Size(132, 38);
            this.btnBuscarProducto.TabIndex = 2;
            this.btnBuscarProducto.Text = "  Buscar";
            this.btnBuscarProducto.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBuscarProducto.UseVisualStyleBackColor = true;
            this.btnBuscarProducto.Click += new System.EventHandler(this.btnBuscarProducto_Click);
            // 
            // dgvProductos
            // 
            this.dgvProductos.AllowUserToAddRows = false;
            this.dgvProductos.AllowUserToDeleteRows = false;
            this.dgvProductos.AllowUserToResizeRows = false;
            this.dgvProductos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProductos.AutoGenerateColumns = false;
            this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProdNombre,
            this.colProdCategoria,
            this.colProdStock,
            this.colProdPrecio});
            this.dgvProductos.Location = new System.Drawing.Point(16, 70);
            this.dgvProductos.MultiSelect = false;
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.ReadOnly = true;
            this.dgvProductos.RowHeadersVisible = false;
            this.dgvProductos.RowTemplate.Height = 28;
            this.dgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductos.Size = new System.Drawing.Size(948, 174);
            this.dgvProductos.TabIndex = 3;
            this.dgvProductos.SelectionChanged += new System.EventHandler(this.dgvProductos_SelectionChanged);
            // 
            // colProdNombre
            // 
            this.colProdNombre.DataPropertyName = "NombreProducto";
            this.colProdNombre.FillWeight = 175F;
            this.colProdNombre.HeaderText = "Producto";
            this.colProdNombre.MinimumWidth = 140;
            this.colProdNombre.Name = "colProdNombre";
            this.colProdNombre.ReadOnly = true;
            // 
            // colProdCategoria
            // 
            this.colProdCategoria.DataPropertyName = "NombreCategoria";
            this.colProdCategoria.FillWeight = 110F;
            this.colProdCategoria.HeaderText = "Categoría";
            this.colProdCategoria.MinimumWidth = 100;
            this.colProdCategoria.Name = "colProdCategoria";
            this.colProdCategoria.ReadOnly = true;
            // 
            // colProdStock
            // 
            this.colProdStock.DataPropertyName = "StockActual";
            this.colProdStock.FillWeight = 70F;
            this.colProdStock.HeaderText = "Stock";
            this.colProdStock.MinimumWidth = 65;
            this.colProdStock.Name = "colProdStock";
            this.colProdStock.ReadOnly = true;
            // 
            // colProdPrecio
            // 
            this.colProdPrecio.DataPropertyName = "PrecioVenta";
            this.colProdPrecio.FillWeight = 85F;
            this.colProdPrecio.HeaderText = "Precio Venta ($)";
            this.colProdPrecio.MinimumWidth = 85;
            this.colProdPrecio.Name = "colProdPrecio";
            this.colProdPrecio.ReadOnly = true;
            // 
            // lblCantidad
            // 
            this.lblCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(986, 56);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(76, 20);
            this.lblCantidad.TabIndex = 4;
            this.lblCantidad.Text = "Cantidad:";
            // 
            // numCantidad
            // 
            this.numCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numCantidad.Location = new System.Drawing.Point(1106, 53);
            this.numCantidad.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(216, 26);
            this.numCantidad.TabIndex = 5;
            this.numCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPrecio
            // 
            this.lblPrecio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(986, 92);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(77, 20);
            this.lblPrecio.TabIndex = 6;
            this.lblPrecio.Text = "Precio ($):";
            // 
            // txtPrecioUnitario
            // 
            this.txtPrecioUnitario.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPrecioUnitario.Location = new System.Drawing.Point(1106, 89);
            this.txtPrecioUnitario.Name = "txtPrecioUnitario";
            this.txtPrecioUnitario.ReadOnly = true;
            this.txtPrecioUnitario.Size = new System.Drawing.Size(216, 26);
            this.txtPrecioUnitario.TabIndex = 7;
            this.txtPrecioUnitario.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregar.Image = ((System.Drawing.Image)(resources.GetObject("btnAgregar.Image")));
            this.btnAgregar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAgregar.Location = new System.Drawing.Point(986, 134);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Padding = new System.Windows.Forms.Padding(2, 6, 2, 4);
            this.btnAgregar.Size = new System.Drawing.Size(104, 96);
            this.btnAgregar.TabIndex = 8;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAgregar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnQuitar
            // 
            this.btnQuitar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuitar.Image = ((System.Drawing.Image)(resources.GetObject("btnQuitar.Image")));
            this.btnQuitar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuitar.Location = new System.Drawing.Point(1102, 134);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Padding = new System.Windows.Forms.Padding(2, 6, 2, 4);
            this.btnQuitar.Size = new System.Drawing.Size(104, 96);
            this.btnQuitar.TabIndex = 9;
            this.btnQuitar.Text = "Quitar";
            this.btnQuitar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuitar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnQuitar.UseVisualStyleBackColor = true;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLimpiar.Image = ((System.Drawing.Image)(resources.GetObject("btnLimpiar.Image")));
            this.btnLimpiar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnLimpiar.Location = new System.Drawing.Point(1218, 134);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Padding = new System.Windows.Forms.Padding(2, 6, 2, 4);
            this.btnLimpiar.Size = new System.Drawing.Size(104, 96);
            this.btnLimpiar.TabIndex = 10;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnLimpiar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // grpDetalle
            // 
            this.grpDetalle.Controls.Add(this.txtTotal);
            this.grpDetalle.Controls.Add(this.lblTotal);
            this.grpDetalle.Controls.Add(this.txtIva);
            this.grpDetalle.Controls.Add(this.lblIva);
            this.grpDetalle.Controls.Add(this.txtDescuento);
            this.grpDetalle.Controls.Add(this.lblDescuento);
            this.grpDetalle.Controls.Add(this.txtSubtotal);
            this.grpDetalle.Controls.Add(this.lblSubtotal);
            this.grpDetalle.Controls.Add(this.lblInfoFrecuente);
            this.grpDetalle.Controls.Add(this.chkDescuentoFrecuente);
            this.grpDetalle.Controls.Add(this.dgvDetalle);
            this.grpDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDetalle.Location = new System.Drawing.Point(16, 274);
            this.grpDetalle.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.grpDetalle.Name = "grpDetalle";
            this.grpDetalle.Size = new System.Drawing.Size(1338, 258);
            this.grpDetalle.TabIndex = 1;
            this.grpDetalle.TabStop = false;
            this.grpDetalle.Text = "Productos en Factura";
            // 
            // dgvDetalle
            // 
            this.dgvDetalle.AllowUserToAddRows = false;
            this.dgvDetalle.AllowUserToDeleteRows = false;
            this.dgvDetalle.AllowUserToResizeRows = false;
            this.dgvDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDetalle.AutoGenerateColumns = false;
            this.dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalle.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDetId,
            this.colDetProducto,
            this.colDetCantidad,
            this.colDetPrecio,
            this.colDetSubtotal});
            this.dgvDetalle.Location = new System.Drawing.Point(16, 30);
            this.dgvDetalle.MultiSelect = false;
            this.dgvDetalle.Name = "dgvDetalle";
            this.dgvDetalle.ReadOnly = true;
            this.dgvDetalle.RowHeadersVisible = false;
            this.dgvDetalle.RowTemplate.Height = 28;
            this.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalle.Size = new System.Drawing.Size(948, 214);
            this.dgvDetalle.TabIndex = 0;
            // 
            // colDetId
            // 
            this.colDetId.DataPropertyName = "IDProducto";
            this.colDetId.HeaderText = "ID";
            this.colDetId.Name = "colDetId";
            this.colDetId.ReadOnly = true;
            this.colDetId.Visible = false;
            // 
            // colDetProducto
            // 
            this.colDetProducto.DataPropertyName = "Producto";
            this.colDetProducto.FillWeight = 190F;
            this.colDetProducto.HeaderText = "Producto";
            this.colDetProducto.MinimumWidth = 150;
            this.colDetProducto.Name = "colDetProducto";
            this.colDetProducto.ReadOnly = true;
            // 
            // colDetCantidad
            // 
            this.colDetCantidad.DataPropertyName = "Cantidad";
            this.colDetCantidad.FillWeight = 70F;
            this.colDetCantidad.HeaderText = "Cantidad";
            this.colDetCantidad.MinimumWidth = 70;
            this.colDetCantidad.Name = "colDetCantidad";
            this.colDetCantidad.ReadOnly = true;
            // 
            // colDetPrecio
            // 
            this.colDetPrecio.DataPropertyName = "PrecioUnitario";
            this.colDetPrecio.FillWeight = 80F;
            this.colDetPrecio.HeaderText = "P. Unit.";
            this.colDetPrecio.MinimumWidth = 80;
            this.colDetPrecio.Name = "colDetPrecio";
            this.colDetPrecio.ReadOnly = true;
            // 
            // colDetSubtotal
            // 
            this.colDetSubtotal.DataPropertyName = "SubtotalLinea";
            this.colDetSubtotal.FillWeight = 85F;
            this.colDetSubtotal.HeaderText = "Subtotal";
            this.colDetSubtotal.MinimumWidth = 85;
            this.colDetSubtotal.Name = "colDetSubtotal";
            this.colDetSubtotal.ReadOnly = true;
            // 
            // chkDescuentoFrecuente
            // 
            this.chkDescuentoFrecuente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkDescuentoFrecuente.AutoSize = true;
            this.chkDescuentoFrecuente.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDescuentoFrecuente.ForeColor = System.Drawing.Color.DarkGreen;
            this.chkDescuentoFrecuente.Location = new System.Drawing.Point(986, 24);
            this.chkDescuentoFrecuente.Name = "chkDescuentoFrecuente";
            this.chkDescuentoFrecuente.Size = new System.Drawing.Size(260, 22);
            this.chkDescuentoFrecuente.TabIndex = 1;
            this.chkDescuentoFrecuente.Text = "Aplicar descuento frecuente (3%)";
            this.chkDescuentoFrecuente.UseVisualStyleBackColor = true;
            this.chkDescuentoFrecuente.Visible = false;
            this.chkDescuentoFrecuente.CheckedChanged += new System.EventHandler(this.chkDescuentoFrecuente_CheckedChanged);
            // 
            // lblInfoFrecuente
            // 
            this.lblInfoFrecuente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfoFrecuente.AutoSize = true;
            this.lblInfoFrecuente.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoFrecuente.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblInfoFrecuente.Location = new System.Drawing.Point(1006, 48);
            this.lblInfoFrecuente.Name = "lblInfoFrecuente";
            this.lblInfoFrecuente.Size = new System.Drawing.Size(180, 17);
            this.lblInfoFrecuente.TabIndex = 2;
            this.lblInfoFrecuente.Text = "Compra #3 del mes · Ahorro: -$0.00";
            this.lblInfoFrecuente.Visible = false;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Location = new System.Drawing.Point(986, 76);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(75, 20);
            this.lblSubtotal.TabIndex = 3;
            this.lblSubtotal.Text = "Subtotal:";
            // 
            // txtSubtotal
            // 
            this.txtSubtotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSubtotal.Location = new System.Drawing.Point(1106, 73);
            this.txtSubtotal.Name = "txtSubtotal";
            this.txtSubtotal.ReadOnly = true;
            this.txtSubtotal.Size = new System.Drawing.Size(216, 26);
            this.txtSubtotal.TabIndex = 4;
            this.txtSubtotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblDescuento
            // 
            this.lblDescuento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Location = new System.Drawing.Point(986, 112);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(89, 20);
            this.lblDescuento.TabIndex = 5;
            this.lblDescuento.Text = "Descuento:";
            // 
            // txtDescuento
            // 
            this.txtDescuento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescuento.Location = new System.Drawing.Point(1106, 109);
            this.txtDescuento.Name = "txtDescuento";
            this.txtDescuento.Size = new System.Drawing.Size(216, 26);
            this.txtDescuento.TabIndex = 6;
            this.txtDescuento.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDescuento.TextChanged += new System.EventHandler(this.txtDescuento_TextChanged);
            // 
            // lblIva
            // 
            this.lblIva.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIva.AutoSize = true;
            this.lblIva.Location = new System.Drawing.Point(986, 148);
            this.lblIva.Name = "lblIva";
            this.lblIva.Size = new System.Drawing.Size(76, 20);
            this.lblIva.TabIndex = 7;
            this.lblIva.Text = "IVA 15%:";
            // 
            // txtIva
            // 
            this.txtIva.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIva.Location = new System.Drawing.Point(1106, 145);
            this.txtIva.Name = "txtIva";
            this.txtIva.ReadOnly = true;
            this.txtIva.Size = new System.Drawing.Size(216, 26);
            this.txtIva.TabIndex = 8;
            this.txtIva.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(986, 188);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(64, 22);
            this.lblTotal.TabIndex = 9;
            this.lblTotal.Text = "Total:";
            // 
            // txtTotal
            // 
            this.txtTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.Location = new System.Drawing.Point(1106, 184);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(216, 28);
            this.txtTotal.TabIndex = 10;
            this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // frmFacturacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1370, 760);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.panelTop);
            this.Name = "frmFacturacion";
            this.Text = "Facturación — Nueva Venta";
            this.Load += new System.EventHandler(this.frmFacturacion_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            this.grpMetodoPago.ResumeLayout(false);
            this.grpMetodoPago.PerformLayout();
            this.grpFecha.ResumeLayout(false);
            this.grpFecha.PerformLayout();
            this.grpAcciones.ResumeLayout(false);
            this.pnlResumenVenta.ResumeLayout(false);
            this.pnlResumenVenta.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.grpProductos.ResumeLayout(false);
            this.grpProductos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            this.grpDetalle.ResumeLayout(false);
            this.grpDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Label lblIdentificacion;
        private System.Windows.Forms.TextBox txtIdentificacion;
        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.TextBox txtNombres;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.RadioButton rbRuc;
        private System.Windows.Forms.RadioButton rbConsumidorFinal;
        private System.Windows.Forms.Button btnBuscarCliente;
        private System.Windows.Forms.GroupBox grpMetodoPago;
        private System.Windows.Forms.RadioButton rbEfectivo;
        private System.Windows.Forms.RadioButton rbTarjeta;
        private System.Windows.Forms.GroupBox grpFecha;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.GroupBox grpAcciones;
        private System.Windows.Forms.Button btnImprimirFactura;
        private System.Windows.Forms.Panel pnlResumenVenta;
        private System.Windows.Forms.Label lblResumenTitulo;
        private System.Windows.Forms.Label lblResumenTotalLabel;
        private System.Windows.Forms.Label lblResumenTotalValor;
        private System.Windows.Forms.Label lblResumenArticulos;
        private System.Windows.Forms.Label lblResumenDescuento;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox grpProductos;
        private System.Windows.Forms.Label lblBuscarProd;
        private System.Windows.Forms.TextBox txtBuscarProducto;
        private System.Windows.Forms.Button btnBuscarProducto;
        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdPrecio;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TextBox txtPrecioUnitario;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.GroupBox grpDetalle;
        private System.Windows.Forms.DataGridView dgvDetalle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetSubtotal;
        private System.Windows.Forms.CheckBox chkDescuentoFrecuente;
        private System.Windows.Forms.Label lblInfoFrecuente;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.TextBox txtDescuento;
        private System.Windows.Forms.Label lblIva;
        private System.Windows.Forms.TextBox txtIva;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtTotal;
    }
}
