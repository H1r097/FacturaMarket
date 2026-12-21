using Controlador;
using Controlador.Inventario;
using Entidades.ClasesPersonalizadas;
using ProyectoFacturaMarket.Estilos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Reportes
{
    public partial class frmReporteProductos : Form
    {
        private readonly ProductoLN productoLN = new ProductoLN();
        private bool inicializando;

        public frmReporteProductos()
        {
            InitializeComponent();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            colPrecioCosto.DefaultCellStyle.Format = "N2";
            colPrecioVenta.DefaultCellStyle.Format = "N2";
            colStockActual.DefaultCellStyle.Format = "N0";
            colStockMinimo.DefaultCellStyle.Format = "N0";
            colValorInventario.DefaultCellStyle.Format = "N2";

            inicializando = true;
            cmbEstadoFiltro.SelectedIndex = 0; // Todos
            inicializando = false;
        }

        private void frmReporteProductos_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
            CargarReporte();
        }

        private void CargarReporte()
        {
            try
            {
                List<ProductoVista> todos = productoLN.ListarProductosVista(textBox1.Text.Trim());
                int estadoIdx = cmbEstadoFiltro.SelectedIndex;

                IEnumerable<ProductoVista> filtrados = todos;
                if (estadoIdx == 1)
                    filtrados = filtrados.Where(p => p.EstadoStock == "NORMAL");
                else if (estadoIdx == 2)
                    filtrados = filtrados.Where(p => p.EstadoStock == "STOCK BAJO");
                else if (estadoIdx == 3)
                    filtrados = filtrados.Where(p => p.EstadoStock == "AGOTADO");

                List<ProductoReporteFila> filas = filtrados
                    .OrderBy(p => p.StockActual)
                    .ThenBy(p => p.NombreProducto)
                    .Select(p => new ProductoReporteFila
                    {
                        IDProducto = p.IDProducto,
                        NombreProducto = p.NombreProducto,
                        NombreCategoria = p.NombreCategoria,
                        PrecioCosto = p.PrecioCosto,
                        PrecioVenta = p.PrecioVenta,
                        StockActual = p.StockActual,
                        StockMinimo = p.StockMinimo,
                        EstadoStock = p.EstadoStock,
                        ValorInventario = p.StockActual * p.PrecioCosto
                    })
                    .ToList();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = filas;
                dataGridView1.ClearSelection();

                int totalProductos = todos.Count;
                int unidadesTotales = todos.Sum(p => p.StockActual);
                int normales = todos.Count(p => p.EstadoStock == "NORMAL");
                int stockBajo = todos.Count(p => p.EstadoStock == "STOCK BAJO");
                int agotados = todos.Count(p => p.EstadoStock == "AGOTADO");

                lblResumen.Text = string.Format(
                    CultureInfo.CurrentCulture,
                    "Total productos: {0:N0}   |   Unidades en existencia: {1:N0}   |   Normal: {2:N0}   |   Stock bajo: {3:N0}   |   Agotados: {4:N0}",
                    totalProductos,
                    unidadesTotales,
                    normales,
                    stockBajo,
                    agotados);
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Reporte de Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar reporte de productos:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Filtros_Changed(object sender, EventArgs e)
        {
            if (!inicializando)
                CargarReporte();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            CargarReporte();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView1.Rows.Count)
                return;

            ProductoReporteFila fila = dataGridView1.Rows[e.RowIndex].DataBoundItem as ProductoReporteFila;
            if (fila == null)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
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
                row.DefaultCellStyle.BackColor = dataGridView1.DefaultCellStyle.BackColor;
                row.DefaultCellStyle.ForeColor = dataGridView1.DefaultCellStyle.ForeColor;
            }
        }

        private sealed class ProductoReporteFila
        {
            public int IDProducto { get; set; }
            public string NombreProducto { get; set; }
            public string NombreCategoria { get; set; }
            public decimal PrecioCosto { get; set; }
            public decimal PrecioVenta { get; set; }
            public int StockActual { get; set; }
            public int StockMinimo { get; set; }
            public string EstadoStock { get; set; }
            public decimal ValorInventario { get; set; }
        }
    }
}

