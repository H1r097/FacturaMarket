namespace ProyectoFacturaMarket.Reportes
{
    partial class frmReporteClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReporteClientes));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.panelTop = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipoFiltro = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblResumen = new System.Windows.Forms.Label();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colIDCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIdentificacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipoId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoriaCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colComprasMes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescuentoMes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colComprasTotales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalComprado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.AutoSize = false;
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1});
            this.toolStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow;
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(3, 12, 3, 6);
            this.toolStrip1.Size = new System.Drawing.Size(96, 560);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.AutoSize = false;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Margin = new System.Windows.Forms.Padding(2, 6, 2, 6);
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(86, 62);
            this.toolStripButton1.Text = "Actualizar";
            this.toolStripButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.textBox1);
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Controls.Add(this.cmbTipoFiltro);
            this.panelTop.Controls.Add(this.lblTipo);
            this.panelTop.Controls.Add(this.label2);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(96, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(984, 108);
            this.panelTop.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(420, 29);
            this.label2.TabIndex = 0;
            this.label2.Text = "Reporte de Clientes y Frecuencia";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(22, 62);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(99, 20);
            this.lblTipo.TabIndex = 1;
            this.lblTipo.Text = "Clasificación:";
            // 
            // cmbTipoFiltro
            // 
            this.cmbTipoFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoFiltro.FormattingEnabled = true;
            this.cmbTipoFiltro.Items.AddRange(new object[] {
            "Todos los clientes",
            "Consumidor Final (9999999999999)",
            "Clientes Frecuentes (3+ compras/mes)",
            "Clientes Regulares"});
            this.cmbTipoFiltro.Location = new System.Drawing.Point(128, 58);
            this.cmbTipoFiltro.Name = "cmbTipoFiltro";
            this.cmbTipoFiltro.Size = new System.Drawing.Size(290, 28);
            this.cmbTipoFiltro.TabIndex = 2;
            this.cmbTipoFiltro.SelectedIndexChanged += new System.EventHandler(this.Filtros_Changed);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(695, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Filtrar:";
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox1.Location = new System.Drawing.Point(756, 59);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(210, 26);
            this.textBox1.TabIndex = 4;
            this.textBox1.TextChanged += new System.EventHandler(this.Filtros_Changed);
            // 
            // panelBottom
            // 
            this.panelBottom.Controls.Add(this.lblResumen);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(96, 514);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(984, 46);
            this.panelBottom.TabIndex = 2;
            // 
            // lblResumen
            // 
            this.lblResumen.AutoSize = true;
            this.lblResumen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumen.Location = new System.Drawing.Point(18, 13);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(180, 20);
            this.lblResumen.TabIndex = 0;
            this.lblResumen.Text = "Resumen de clientes";
            // 
            // panelGrid
            // 
            this.panelGrid.Controls.Add(this.dataGridView1);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(96, 108);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(16, 4, 16, 8);
            this.panelGrid.Size = new System.Drawing.Size(984, 406);
            this.panelGrid.TabIndex = 3;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIDCliente,
            this.colIdentificacion,
            this.colNombre,
            this.colTipoId,
            this.colCategoriaCliente,
            this.colComprasMes,
            this.colDescuentoMes,
            this.colComprasTotales,
            this.colTotalComprado});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(16, 4);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 40;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(952, 394);
            this.dataGridView1.TabIndex = 0;
            // 
            // colIDCliente
            // 
            this.colIDCliente.DataPropertyName = "IDCliente";
            this.colIDCliente.FillWeight = 40F;
            this.colIDCliente.HeaderText = "ID";
            this.colIDCliente.MinimumWidth = 45;
            this.colIDCliente.Name = "colIDCliente";
            this.colIDCliente.ReadOnly = true;
            // 
            // colIdentificacion
            // 
            this.colIdentificacion.DataPropertyName = "Identificacion";
            this.colIdentificacion.FillWeight = 100F;
            this.colIdentificacion.HeaderText = "Identificación";
            this.colIdentificacion.MinimumWidth = 100;
            this.colIdentificacion.Name = "colIdentificacion";
            this.colIdentificacion.ReadOnly = true;
            // 
            // colNombre
            // 
            this.colNombre.DataPropertyName = "NombreCompleto";
            this.colNombre.FillWeight = 150F;
            this.colNombre.HeaderText = "Cliente";
            this.colNombre.MinimumWidth = 130;
            this.colNombre.Name = "colNombre";
            this.colNombre.ReadOnly = true;
            // 
            // colTipoId
            // 
            this.colTipoId.DataPropertyName = "TipoIdentificacion";
            this.colTipoId.FillWeight = 90F;
            this.colTipoId.HeaderText = "Tipo ID";
            this.colTipoId.MinimumWidth = 85;
            this.colTipoId.Name = "colTipoId";
            this.colTipoId.ReadOnly = true;
            // 
            // colCategoriaCliente
            // 
            this.colCategoriaCliente.DataPropertyName = "CategoriaCliente";
            this.colCategoriaCliente.FillWeight = 115F;
            this.colCategoriaCliente.HeaderText = "Clasificación";
            this.colCategoriaCliente.MinimumWidth = 110;
            this.colCategoriaCliente.Name = "colCategoriaCliente";
            this.colCategoriaCliente.ReadOnly = true;
            // 
            // colComprasMes
            // 
            this.colComprasMes.DataPropertyName = "ComprasMes";
            this.colComprasMes.FillWeight = 80F;
            this.colComprasMes.HeaderText = "Compras Mes";
            this.colComprasMes.MinimumWidth = 80;
            this.colComprasMes.Name = "colComprasMes";
            this.colComprasMes.ReadOnly = true;
            // 
            // colDescuentoMes
            // 
            this.colDescuentoMes.DataPropertyName = "DescuentoMes";
            this.colDescuentoMes.FillWeight = 75F;
            this.colDescuentoMes.HeaderText = "Desc. Mes";
            this.colDescuentoMes.MinimumWidth = 75;
            this.colDescuentoMes.Name = "colDescuentoMes";
            this.colDescuentoMes.ReadOnly = true;
            // 
            // colComprasTotales
            // 
            this.colComprasTotales.DataPropertyName = "ComprasTotales";
            this.colComprasTotales.FillWeight = 80F;
            this.colComprasTotales.HeaderText = "Total Compras";
            this.colComprasTotales.MinimumWidth = 80;
            this.colComprasTotales.Name = "colComprasTotales";
            this.colComprasTotales.ReadOnly = true;
            // 
            // colTotalComprado
            // 
            this.colTotalComprado.DataPropertyName = "TotalComprado";
            this.colTotalComprado.FillWeight = 95F;
            this.colTotalComprado.HeaderText = "Total ($)";
            this.colTotalComprado.MinimumWidth = 90;
            this.colTotalComprado.Name = "colTotalComprado";
            this.colTotalComprado.ReadOnly = true;
            // 
            // frmReporteClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 560);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.toolStrip1);
            this.Name = "frmReporteClientes";
            this.Text = "Reporte de Clientes";
            this.Load += new System.EventHandler(this.frmReporteClientes_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipoFiltro;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIDCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdentificacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipoId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoriaCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colComprasMes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescuentoMes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colComprasTotales;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalComprado;
    }
}

