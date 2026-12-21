using Controlador;
using Controlador.Inventario;
using Entidades.ClasesPersonalizadas;
using Entidades.Inventario;
using ProyectoFacturaMarket.Estilos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Inventario
{
    public partial class frmInventario : Form
    {
        private readonly ProductoLN productoLN = new ProductoLN();
        private readonly CategoriaLN categoriaLN = new CategoriaLN();
        private bool cargandoFiltros;

        public frmInventario()
        {
            InitializeComponent();
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            colPrecioVenta.DefaultCellStyle.Format = "N2";
            colStockActual.DefaultCellStyle.Format = "N0";
            colStockMinimo.DefaultCellStyle.Format = "N0";
        }

        private void frmInventario_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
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

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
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

                int total = filas.Count;
                int normales = filas.Count(p => p.StockActual > p.StockMinimo);
                int bajo = filas.Count(p => p.StockActual > 0 && p.StockActual <= p.StockMinimo);
                int agotados = filas.Count(p => p.StockActual <= 0);

                lblTotalProductosValor.Text = total.ToString("N0");
                lblStockNormalValor.Text = normales.ToString("N0");
                lblStockBajoValor.Text = bajo.ToString("N0");
                lblAgotadosValor.Text = agotados.ToString("N0");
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

        private void dgvInventario_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvInventario.Rows.Count)
                return;

            ProductoVista fila = dgvInventario.Rows[e.RowIndex].DataBoundItem as ProductoVista;
            if (fila == null)
                return;

            DataGridViewRow row = dgvInventario.Rows[e.RowIndex];
            if (fila.StockActual <= 0)
            {
                row.DefaultCellStyle.BackColor = Color.MistyRose;
                row.DefaultCellStyle.ForeColor = Color.DarkRed;
            }
            else if (fila.StockActual <= fila.StockMinimo)
            {
                row.DefaultCellStyle.BackColor = Color.LemonChiffon;
                row.DefaultCellStyle.ForeColor = Color.DarkGoldenrod;
            }
            else
            {
                row.DefaultCellStyle.BackColor = dgvInventario.DefaultCellStyle.BackColor;
                row.DefaultCellStyle.ForeColor = dgvInventario.DefaultCellStyle.ForeColor;
            }
        }
    }
}

