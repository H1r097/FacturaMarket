using Controlador;
using Controlador.Inventario;
using Entidades.ClasesPersonalizadas;
using Entidades.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Inventario
{
    public partial class FrmInventario : Form
    {
        private readonly ProductoLN productoLN = new ProductoLN();
        private readonly CategoriaLN categoriaLN = new CategoriaLN();
        private bool cargandoFiltros;

        public FrmInventario()
        {
            InitializeComponent();
            Load += FrmInventario_Load;
            txtBuscar.TextChanged += Filtros_Changed;
            cmbFiltroCategoria.SelectedIndexChanged += Filtros_Changed;
            btnBuscar.Click += BtnBuscar_Click;
            btnRefrescar.Click += BtnRefrescar_Click;
            dgvInventario.CellFormatting += DgvInventario_CellFormatting;

            colStockActual.DefaultCellStyle.Format = "N0";
            colStockMinimo.DefaultCellStyle.Format = "N0";
        }

        private void FrmInventario_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            cargandoFiltros = true;
            try
            {
                List<Categoria> categorias = categoriaLN.ListarCategorias();
                categorias.Insert(0, new Categoria { IDCategoria = 0, NombreCategoria = "Todas las categorías", Estado = true });
                cmbFiltroCategoria.DataSource = null;
                cmbFiltroCategoria.DisplayMember = "NombreCategoria";
                cmbFiltroCategoria.ValueMember = "IDCategoria";
                cmbFiltroCategoria.DataSource = categorias;
                cmbFiltroCategoria.SelectedValue = 0;
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar inventario", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No fue posible cargar el inventario:\r\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cargandoFiltros = false;
            }

            AplicarFiltros();
        }

        private void Filtros_Changed(object sender, EventArgs e)
        {
            if (!cargandoFiltros)
                AplicarFiltros();
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void AplicarFiltros()
        {
            try
            {
                string texto = txtBuscar.Text.Trim();
                int idCategoria = 0;
                if (cmbFiltroCategoria.SelectedValue != null && !(cmbFiltroCategoria.SelectedValue is Categoria))
                    int.TryParse(Convert.ToString(cmbFiltroCategoria.SelectedValue), out idCategoria);

                List<ProductoVista> filas = productoLN.ListarProductosVista(texto, idCategoria);

                dgvInventario.DataSource = null;
                dgvInventario.DataSource = filas;
                lblTotalProductosValor.Text = filas.Count.ToString();
                lblStockCriticoValor.Text = filas.Count(p => p.StockActual <= p.StockMinimo).ToString();
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Error al filtrar inventario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No fue posible consultar el inventario:\r\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvInventario_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvInventario.Rows.Count)
                return;

            ProductoVista fila = dgvInventario.Rows[e.RowIndex].DataBoundItem as ProductoVista;
            if (fila == null)
                return;

            DataGridViewRow row = dgvInventario.Rows[e.RowIndex];
            if (fila.StockActual <= 0)
            {
                row.DefaultCellStyle.BackColor = System.Drawing.Color.MistyRose;
                row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkRed;
            }
            else if (fila.StockActual <= fila.StockMinimo)
            {
                row.DefaultCellStyle.BackColor = System.Drawing.Color.LemonChiffon;
                row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkGoldenrod;
            }
            else
            {
                row.DefaultCellStyle.BackColor = dgvInventario.DefaultCellStyle.BackColor;
                row.DefaultCellStyle.ForeColor = dgvInventario.DefaultCellStyle.ForeColor;
            }
        }
    }
}
