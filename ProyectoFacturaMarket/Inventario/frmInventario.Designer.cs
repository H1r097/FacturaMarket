namespace ProyectoFacturaMarket.Inventario
{
    partial class frmInventario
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbFiltroCategoria = new System.Windows.Forms.ComboBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblTotalProductos = new System.Windows.Forms.Label();
            this.lblTotalProductosValor = new System.Windows.Forms.Label();
            this.lblStockNormal = new System.Windows.Forms.Label();
            this.lblStockNormalValor = new System.Windows.Forms.Label();
            this.lblStockBajo = new System.Windows.Forms.Label();
            this.lblStockBajoValor = new System.Windows.Forms.Label();
            this.lblAgotados = new System.Windows.Forms.Label();
            this.lblAgotadosValor = new System.Windows.Forms.Label();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dgvInventario = new System.Windows.Forms.DataGridView();
            this.colIDProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombreProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombreCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecioVenta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStockActual = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStockMinimo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstadoStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTarifaIva = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnRefrescar);
            this.panelTop.Controls.Add(this.btnBuscar);
            this.panelTop.Controls.Add(this.cmbFiltroCategoria);
            this.panelTop.Controls.Add(this.lblCategoria);
            this.panelTop.Controls.Add(this.txtBuscar);
            this.panelTop.Controls.Add(this.lblBuscar);
            this.panelTop.Controls.Add(this.lblTitulo);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1080, 108);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(20, 16);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(345, 29);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Control de Inventario y Alertas";
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(22, 62);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(61, 20);
            this.lblBuscar.TabIndex = 1;
            this.lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(92, 59);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(250, 26);
            this.txtBuscar.TabIndex = 2;
            this.txtBuscar.TextChanged += new System.EventHandler(this.Filtros_Changed);
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(366, 62);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(80, 20);
            this.lblCategoria.TabIndex = 3;
            this.lblCategoria.Text = "Categoría:";
            // 
            // cmbFiltroCategoria
            // 
            this.cmbFiltroCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroCategoria.FormattingEnabled = true;
            this.cmbFiltroCategoria.Location = new System.Drawing.Point(452, 58);
            this.cmbFiltroCategoria.Name = "cmbFiltroCategoria";
            this.cmbFiltroCategoria.Size = new System.Drawing.Size(230, 28);
            this.cmbFiltroCategoria.TabIndex = 4;
            this.cmbFiltroCategoria.SelectedIndexChanged += new System.EventHandler(this.Filtros_Changed);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscar.Location = new System.Drawing.Point(842, 55);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(105, 34);
            this.btnBuscar.TabIndex = 5;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefrescar.Location = new System.Drawing.Point(957, 55);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(105, 34);
            this.btnRefrescar.TabIndex = 6;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // panelBottom
            // 
            this.panelBottom.Controls.Add(this.lblAgotadosValor);
            this.panelBottom.Controls.Add(this.lblAgotados);
            this.panelBottom.Controls.Add(this.lblStockBajoValor);
            this.panelBottom.Controls.Add(this.lblStockBajo);
            this.panelBottom.Controls.Add(this.lblStockNormalValor);
            this.panelBottom.Controls.Add(this.lblStockNormal);
            this.panelBottom.Controls.Add(this.lblTotalProductosValor);
            this.panelBottom.Controls.Add(this.lblTotalProductos);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 520);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1080, 50);
            this.panelBottom.TabIndex = 1;
            // 
            // lblTotalProductos
            // 
            this.lblTotalProductos.AutoSize = true;
            this.lblTotalProductos.Location = new System.Drawing.Point(20, 15);
            this.lblTotalProductos.Name = "lblTotalProductos";
            this.lblTotalProductos.Size = new System.Drawing.Size(124, 20);
            this.lblTotalProductos.TabIndex = 0;
            this.lblTotalProductos.Text = "Total productos:";
            // 
            // lblTotalProductosValor
            // 
            this.lblTotalProductosValor.AutoSize = true;
            this.lblTotalProductosValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalProductosValor.Location = new System.Drawing.Point(150, 15);
            this.lblTotalProductosValor.Name = "lblTotalProductosValor";
            this.lblTotalProductosValor.Size = new System.Drawing.Size(20, 20);
            this.lblTotalProductosValor.TabIndex = 1;
            this.lblTotalProductosValor.Text = "0";
            // 
            // lblStockNormal
            // 
            this.lblStockNormal.AutoSize = true;
            this.lblStockNormal.Location = new System.Drawing.Point(240, 15);
            this.lblStockNormal.Name = "lblStockNormal";
            this.lblStockNormal.Size = new System.Drawing.Size(102, 20);
            this.lblStockNormal.TabIndex = 2;
            this.lblStockNormal.Text = "Stock normal:";
            // 
            // lblStockNormalValor
            // 
            this.lblStockNormalValor.AutoSize = true;
            this.lblStockNormalValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStockNormalValor.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblStockNormalValor.Location = new System.Drawing.Point(348, 15);
            this.lblStockNormalValor.Name = "lblStockNormalValor";
            this.lblStockNormalValor.Size = new System.Drawing.Size(20, 20);
            this.lblStockNormalValor.TabIndex = 3;
            this.lblStockNormalValor.Text = "0";
            // 
            // lblStockBajo
            // 
            this.lblStockBajo.AutoSize = true;
            this.lblStockBajo.Location = new System.Drawing.Point(435, 15);
            this.lblStockBajo.Name = "lblStockBajo";
            this.lblStockBajo.Size = new System.Drawing.Size(87, 20);
            this.lblStockBajo.TabIndex = 4;
            this.lblStockBajo.Text = "Stock bajo:";
            // 
            // lblStockBajoValor
            // 
            this.lblStockBajoValor.AutoSize = true;
            this.lblStockBajoValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStockBajoValor.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.lblStockBajoValor.Location = new System.Drawing.Point(528, 15);
            this.lblStockBajoValor.Name = "lblStockBajoValor";
            this.lblStockBajoValor.Size = new System.Drawing.Size(20, 20);
            this.lblStockBajoValor.TabIndex = 5;
            this.lblStockBajoValor.Text = "0";
            // 
            // lblAgotados
            // 
            this.lblAgotados.AutoSize = true;
            this.lblAgotados.Location = new System.Drawing.Point(615, 15);
            this.lblAgotados.Name = "lblAgotados";
            this.lblAgotados.Size = new System.Drawing.Size(83, 20);
            this.lblAgotados.TabIndex = 6;
            this.lblAgotados.Text = "Agotados:";
            // 
            // lblAgotadosValor
            // 
            this.lblAgotadosValor.AutoSize = true;
            this.lblAgotadosValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAgotadosValor.ForeColor = System.Drawing.Color.DarkRed;
            this.lblAgotadosValor.Location = new System.Drawing.Point(704, 15);
            this.lblAgotadosValor.Name = "lblAgotadosValor";
            this.lblAgotadosValor.Size = new System.Drawing.Size(20, 20);
            this.lblAgotadosValor.TabIndex = 7;
            this.lblAgotadosValor.Text = "0";
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.dgvInventario);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(0, 108);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(16, 4, 16, 8);
            this.panelGrid.Size = new System.Drawing.Size(1080, 412);
            this.panelGrid.TabIndex = 2;
            // 
            // dgvInventario
            // 
            this.dgvInventario.AllowUserToAddRows = false;
            this.dgvInventario.AllowUserToDeleteRows = false;
            this.dgvInventario.AutoGenerateColumns = false;
            this.dgvInventario.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventario.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIDProducto,
            this.colNombreProducto,
            this.colNombreCategoria,
            this.colPrecioVenta,
            this.colStockActual,
            this.colStockMinimo,
            this.colEstadoStock,
            this.colTarifaIva});
            this.dgvInventario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInventario.Location = new System.Drawing.Point(16, 4);
            this.dgvInventario.MultiSelect = false;
            this.dgvInventario.Name = "dgvInventario";
            this.dgvInventario.ReadOnly = true;
            this.dgvInventario.RowHeadersWidth = 40;
            this.dgvInventario.RowTemplate.Height = 28;
            this.dgvInventario.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventario.Size = new System.Drawing.Size(1048, 400);
            this.dgvInventario.TabIndex = 0;
            this.dgvInventario.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvInventario_CellFormatting);
            // 
            // colIDProducto
            // 
            this.colIDProducto.DataPropertyName = "IDProducto";
            this.colIDProducto.FillWeight = 40F;
            this.colIDProducto.HeaderText = "ID";
            this.colIDProducto.MinimumWidth = 45;
            this.colIDProducto.Name = "colIDProducto";
            this.colIDProducto.ReadOnly = true;
            // 
            // colNombreProducto
            // 
            this.colNombreProducto.DataPropertyName = "NombreProducto";
            this.colNombreProducto.FillWeight = 165F;
            this.colNombreProducto.HeaderText = "Producto";
            this.colNombreProducto.MinimumWidth = 140;
            this.colNombreProducto.Name = "colNombreProducto";
            this.colNombreProducto.ReadOnly = true;
            // 
            // colNombreCategoria
            // 
            this.colNombreCategoria.DataPropertyName = "NombreCategoria";
            this.colNombreCategoria.FillWeight = 110F;
            this.colNombreCategoria.HeaderText = "Categoría";
            this.colNombreCategoria.MinimumWidth = 100;
            this.colNombreCategoria.Name = "colNombreCategoria";
            this.colNombreCategoria.ReadOnly = true;
            // 
            // colPrecioVenta
            // 
            this.colPrecioVenta.DataPropertyName = "PrecioVenta";
            this.colPrecioVenta.FillWeight = 80F;
            this.colPrecioVenta.HeaderText = "Precio Venta";
            this.colPrecioVenta.MinimumWidth = 80;
            this.colPrecioVenta.Name = "colPrecioVenta";
            this.colPrecioVenta.ReadOnly = true;
            // 
            // colStockActual
            // 
            this.colStockActual.DataPropertyName = "StockActual";
            this.colStockActual.FillWeight = 75F;
            this.colStockActual.HeaderText = "Stock Actual";
            this.colStockActual.MinimumWidth = 75;
            this.colStockActual.Name = "colStockActual";
            this.colStockActual.ReadOnly = true;
            // 
            // colStockMinimo
            // 
            this.colStockMinimo.DataPropertyName = "StockMinimo";
            this.colStockMinimo.FillWeight = 75F;
            this.colStockMinimo.HeaderText = "Stock Mínimo";
            this.colStockMinimo.MinimumWidth = 75;
            this.colStockMinimo.Name = "colStockMinimo";
            this.colStockMinimo.ReadOnly = true;
            // 
            // colEstadoStock
            // 
            this.colEstadoStock.DataPropertyName = "EstadoStock";
            this.colEstadoStock.FillWeight = 95F;
            this.colEstadoStock.HeaderText = "Estado de Stock";
            this.colEstadoStock.MinimumWidth = 95;
            this.colEstadoStock.Name = "colEstadoStock";
            this.colEstadoStock.ReadOnly = true;
            // 
            // colTarifaIva
            // 
            this.colTarifaIva.DataPropertyName = "TarifaIva";
            this.colTarifaIva.FillWeight = 60F;
            this.colTarifaIva.HeaderText = "Tarifa IVA";
            this.colTarifaIva.MinimumWidth = 60;
            this.colTarifaIva.Name = "colTarifaIva";
            this.colTarifaIva.ReadOnly = true;
            // 
            // frmInventario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 570);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Name = "frmInventario";
            this.Text = "Consulta de Inventario";
            this.Load += new System.EventHandler(this.frmInventario_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbFiltroCategoria;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblTotalProductos;
        private System.Windows.Forms.Label lblTotalProductosValor;
        private System.Windows.Forms.Label lblStockNormal;
        private System.Windows.Forms.Label lblStockNormalValor;
        private System.Windows.Forms.Label lblStockBajo;
        private System.Windows.Forms.Label lblStockBajoValor;
        private System.Windows.Forms.Label lblAgotados;
        private System.Windows.Forms.Label lblAgotadosValor;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dgvInventario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIDProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombreProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombreCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecioVenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockActual;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockMinimo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstadoStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTarifaIva;
    }
}

