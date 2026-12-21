namespace ProyectoFacturaMarket.Facturacion
{
    partial class frmDetalleCliente
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblDatosCliente = new System.Windows.Forms.Label();
            this.grpKpis = new System.Windows.Forms.GroupBox();
            this.lblTotalCompras = new System.Windows.Forms.Label();
            this.lblTotalComprasValor = new System.Windows.Forms.Label();
            this.lblComprasMes = new System.Windows.Forms.Label();
            this.lblComprasMesValor = new System.Windows.Forms.Label();
            this.lblTotalGastado = new System.Windows.Forms.Label();
            this.lblTotalGastadoValor = new System.Windows.Forms.Label();
            this.lblClasificacion = new System.Windows.Forms.Label();
            this.lblClasificacionValor = new System.Windows.Forms.Label();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnVerDetalle = new System.Windows.Forms.Button();
            this.btnPdf = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colIDFactura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVendedor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescuento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIva = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelTop.SuspendLayout();
            this.grpKpis.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.grpKpis);
            this.panelTop.Controls.Add(this.lblDatosCliente);
            this.panelTop.Controls.Add(this.lblTitulo);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1020, 152);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(18, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(270, 29);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Compras del Cliente";
            // 
            // lblDatosCliente
            // 
            this.lblDatosCliente.AutoSize = true;
            this.lblDatosCliente.Location = new System.Drawing.Point(20, 48);
            this.lblDatosCliente.Name = "lblDatosCliente";
            this.lblDatosCliente.Size = new System.Drawing.Size(160, 20);
            this.lblDatosCliente.TabIndex = 1;
            this.lblDatosCliente.Text = "Datos del cliente...";
            // 
            // grpKpis
            // 
            this.grpKpis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpKpis.Controls.Add(this.lblClasificacionValor);
            this.grpKpis.Controls.Add(this.lblClasificacion);
            this.grpKpis.Controls.Add(this.lblTotalGastadoValor);
            this.grpKpis.Controls.Add(this.lblTotalGastado);
            this.grpKpis.Controls.Add(this.lblComprasMesValor);
            this.grpKpis.Controls.Add(this.lblComprasMes);
            this.grpKpis.Controls.Add(this.lblTotalComprasValor);
            this.grpKpis.Controls.Add(this.lblTotalCompras);
            this.grpKpis.Location = new System.Drawing.Point(18, 78);
            this.grpKpis.Name = "grpKpis";
            this.grpKpis.Size = new System.Drawing.Size(984, 64);
            this.grpKpis.TabIndex = 2;
            this.grpKpis.TabStop = false;
            this.grpKpis.Text = "Resumen del Cliente";
            // 
            // lblTotalCompras
            // 
            this.lblTotalCompras.AutoSize = true;
            this.lblTotalCompras.Location = new System.Drawing.Point(16, 28);
            this.lblTotalCompras.Name = "lblTotalCompras";
            this.lblTotalCompras.Size = new System.Drawing.Size(124, 20);
            this.lblTotalCompras.TabIndex = 0;
            this.lblTotalCompras.Text = "Total compras:";
            // 
            // lblTotalComprasValor
            // 
            this.lblTotalComprasValor.AutoSize = true;
            this.lblTotalComprasValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalComprasValor.Location = new System.Drawing.Point(142, 27);
            this.lblTotalComprasValor.Name = "lblTotalComprasValor";
            this.lblTotalComprasValor.Size = new System.Drawing.Size(20, 20);
            this.lblTotalComprasValor.TabIndex = 1;
            this.lblTotalComprasValor.Text = "0";
            // 
            // lblComprasMes
            // 
            this.lblComprasMes.AutoSize = true;
            this.lblComprasMes.Location = new System.Drawing.Point(215, 28);
            this.lblComprasMes.Name = "lblComprasMes";
            this.lblComprasMes.Size = new System.Drawing.Size(134, 20);
            this.lblComprasMes.TabIndex = 2;
            this.lblComprasMes.Text = "Compras del mes:";
            // 
            // lblComprasMesValor
            // 
            this.lblComprasMesValor.AutoSize = true;
            this.lblComprasMesValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComprasMesValor.Location = new System.Drawing.Point(354, 27);
            this.lblComprasMesValor.Name = "lblComprasMesValor";
            this.lblComprasMesValor.Size = new System.Drawing.Size(20, 20);
            this.lblComprasMesValor.TabIndex = 3;
            this.lblComprasMesValor.Text = "0";
            // 
            // lblTotalGastado
            // 
            this.lblTotalGastado.AutoSize = true;
            this.lblTotalGastado.Location = new System.Drawing.Point(430, 28);
            this.lblTotalGastado.Name = "lblTotalGastado";
            this.lblTotalGastado.Size = new System.Drawing.Size(107, 20);
            this.lblTotalGastado.TabIndex = 4;
            this.lblTotalGastado.Text = "Total gastado:";
            // 
            // lblTotalGastadoValor
            // 
            this.lblTotalGastadoValor.AutoSize = true;
            this.lblTotalGastadoValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalGastadoValor.Location = new System.Drawing.Point(542, 27);
            this.lblTotalGastadoValor.Name = "lblTotalGastadoValor";
            this.lblTotalGastadoValor.Size = new System.Drawing.Size(55, 20);
            this.lblTotalGastadoValor.TabIndex = 5;
            this.lblTotalGastadoValor.Text = "$0.00";
            // 
            // lblClasificacion
            // 
            this.lblClasificacion.AutoSize = true;
            this.lblClasificacion.Location = new System.Drawing.Point(655, 28);
            this.lblClasificacion.Name = "lblClasificacion";
            this.lblClasificacion.Size = new System.Drawing.Size(50, 20);
            this.lblClasificacion.TabIndex = 6;
            this.lblClasificacion.Text = "Tipo:";
            // 
            // lblClasificacionValor
            // 
            this.lblClasificacionValor.AutoSize = true;
            this.lblClasificacionValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClasificacionValor.Location = new System.Drawing.Point(710, 27);
            this.lblClasificacionValor.Name = "lblClasificacionValor";
            this.lblClasificacionValor.Size = new System.Drawing.Size(130, 20);
            this.lblClasificacionValor.TabIndex = 7;
            this.lblClasificacionValor.Text = "Cliente Regular";
            // 
            // panelBottom
            // 
            this.panelBottom.Controls.Add(this.btnCerrar);
            this.panelBottom.Controls.Add(this.btnPdf);
            this.panelBottom.Controls.Add(this.btnVerDetalle);
            this.panelBottom.Controls.Add(this.lblHint);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 502);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1020, 58);
            this.panelBottom.TabIndex = 1;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(18, 20);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(370, 20);
            this.lblHint.TabIndex = 0;
            this.lblHint.Text = "Doble clic en una factura para abrir su detalle completo.";
            // 
            // btnVerDetalle
            // 
            this.btnVerDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVerDetalle.Location = new System.Drawing.Point(634, 11);
            this.btnVerDetalle.Name = "btnVerDetalle";
            this.btnVerDetalle.Size = new System.Drawing.Size(120, 36);
            this.btnVerDetalle.TabIndex = 1;
            this.btnVerDetalle.Text = "Ver Detalle";
            this.btnVerDetalle.UseVisualStyleBackColor = true;
            this.btnVerDetalle.Click += new System.EventHandler(this.btnVerDetalle_Click);
            // 
            // btnPdf
            // 
            this.btnPdf.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPdf.Location = new System.Drawing.Point(764, 11);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(120, 36);
            this.btnPdf.TabIndex = 2;
            this.btnPdf.Text = "Factura PDF";
            this.btnPdf.UseVisualStyleBackColor = true;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.Location = new System.Drawing.Point(894, 11);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(110, 36);
            this.btnCerrar.TabIndex = 3;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.dataGridView1);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(0, 152);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(16, 4, 16, 8);
            this.panelGrid.Size = new System.Drawing.Size(1020, 350);
            this.panelGrid.TabIndex = 2;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIDFactura,
            this.colNumero,
            this.colFecha,
            this.colVendedor,
            this.colSubtotal,
            this.colDescuento,
            this.colIva,
            this.colTotal});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(16, 4);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 40;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(988, 338);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // colIDFactura
            // 
            this.colIDFactura.DataPropertyName = "IDFactura";
            this.colIDFactura.HeaderText = "ID";
            this.colIDFactura.Name = "colIDFactura";
            this.colIDFactura.ReadOnly = true;
            this.colIDFactura.Visible = false;
            // 
            // colNumero
            // 
            this.colNumero.DataPropertyName = "NumeroFactura";
            this.colNumero.FillWeight = 120F;
            this.colNumero.HeaderText = "Nro. Factura";
            this.colNumero.MinimumWidth = 115;
            this.colNumero.Name = "colNumero";
            this.colNumero.ReadOnly = true;
            // 
            // colFecha
            // 
            this.colFecha.DataPropertyName = "FechaFactura";
            this.colFecha.FillWeight = 115F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.MinimumWidth = 110;
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            // 
            // colVendedor
            // 
            this.colVendedor.DataPropertyName = "Vendedor";
            this.colVendedor.FillWeight = 135F;
            this.colVendedor.HeaderText = "Atendido por";
            this.colVendedor.MinimumWidth = 120;
            this.colVendedor.Name = "colVendedor";
            this.colVendedor.ReadOnly = true;
            // 
            // colSubtotal
            // 
            this.colSubtotal.DataPropertyName = "Subtotal";
            this.colSubtotal.FillWeight = 80F;
            this.colSubtotal.HeaderText = "Subtotal ($)";
            this.colSubtotal.MinimumWidth = 75;
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            // 
            // colDescuento
            // 
            this.colDescuento.DataPropertyName = "Descuento";
            this.colDescuento.FillWeight = 80F;
            this.colDescuento.HeaderText = "Descuento ($)";
            this.colDescuento.MinimumWidth = 80;
            this.colDescuento.Name = "colDescuento";
            this.colDescuento.ReadOnly = true;
            // 
            // colIva
            // 
            this.colIva.DataPropertyName = "TotalIva";
            this.colIva.FillWeight = 70F;
            this.colIva.HeaderText = "IVA ($)";
            this.colIva.MinimumWidth = 70;
            this.colIva.Name = "colIva";
            this.colIva.ReadOnly = true;
            // 
            // colTotal
            // 
            this.colTotal.DataPropertyName = "TotalPagar";
            this.colTotal.FillWeight = 85F;
            this.colTotal.HeaderText = "Total ($)";
            this.colTotal.MinimumWidth = 80;
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            // 
            // frmDetalleCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCerrar;
            this.ClientSize = new System.Drawing.Size(1020, 560);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Name = "frmDetalleCliente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Detalle de Compras del Cliente";
            this.Load += new System.EventHandler(this.frmDetalleCliente_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.grpKpis.ResumeLayout(false);
            this.grpKpis.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDatosCliente;
        private System.Windows.Forms.GroupBox grpKpis;
        private System.Windows.Forms.Label lblTotalCompras;
        private System.Windows.Forms.Label lblTotalComprasValor;
        private System.Windows.Forms.Label lblComprasMes;
        private System.Windows.Forms.Label lblComprasMesValor;
        private System.Windows.Forms.Label lblTotalGastado;
        private System.Windows.Forms.Label lblTotalGastadoValor;
        private System.Windows.Forms.Label lblClasificacion;
        private System.Windows.Forms.Label lblClasificacionValor;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnVerDetalle;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIDFactura;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVendedor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescuento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIva;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
    }
}

