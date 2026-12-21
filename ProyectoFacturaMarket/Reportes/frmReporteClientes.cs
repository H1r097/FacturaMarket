using Controlador;
using Controlador.Facturacion;
using Entidades.Facturacion;
using ProyectoFacturaMarket.Estilos;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Reportes
{
    public partial class frmReporteClientes : Form
    {
        private readonly ClienteLN clienteLN = new ClienteLN();
        private readonly FacturaLN facturaLN = new FacturaLN();
        private bool inicializando;

        public frmReporteClientes()
        {
            InitializeComponent();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            colComprasMes.DefaultCellStyle.Format = "N0";
            colComprasTotales.DefaultCellStyle.Format = "N0";
            colTotalComprado.DefaultCellStyle.Format = "N2";

            inicializando = true;
            cmbTipoFiltro.SelectedIndex = 0; // Todos
            inicializando = false;
        }

        private void frmReporteClientes_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
            CargarReporte();
        }

        private void CargarReporte()
        {
            try
            {
                DateTime hoy = DateTime.Now;
                List<Cliente> clientes = clienteLN.ListarClientes();
                List<Factura> facturas = facturaLN.ListarFacturas();

                string texto = textBox1.Text.Trim();
                int tipoFiltro = cmbTipoFiltro.SelectedIndex;

                List<ClienteReporteFila> todas = new List<ClienteReporteFila>();

                foreach (Cliente c in clientes)
                {
                    bool esConsumidorFinal = string.Equals(
                        (c.Identificacion ?? string.Empty).Trim(),
                        ClienteLN.IdentificacionConsumidorFinal,
                        StringComparison.OrdinalIgnoreCase);

                    List<Factura> facturasCliente = facturas.Where(f => f.IdCliente == c.IDCliente).ToList();
                    int comprasMes = facturasCliente.Count(f => f.FechaFactura.Year == hoy.Year && f.FechaFactura.Month == hoy.Month);
                    int comprasTotales = facturasCliente.Count;
                    decimal totalComprado = facturasCliente.Sum(f => f.TotalPagar);

                    string categoria;
                    string descuento;
                    if (esConsumidorFinal)
                    {
                        categoria = "Consumidor Final";
                        descuento = "No aplica";
                    }
                    else if (comprasMes >= FacturaLN.CompraMinimaTramo2)
                    {
                        categoria = "Cliente Frecuente";
                        descuento = FacturaLN.PorcentajeTramo2.ToString("0") + "%";
                    }
                    else if (comprasMes >= FacturaLN.CompraMinimaTramo1)
                    {
                        categoria = "Cliente Frecuente";
                        descuento = FacturaLN.PorcentajeTramo1.ToString("0") + "%";
                    }
                    else
                    {
                        categoria = "Cliente Regular";
                        descuento = "0%";
                    }

                    todas.Add(new ClienteReporteFila
                    {
                        IDCliente = c.IDCliente,
                        Identificacion = c.Identificacion,
                        NombreCompleto = ((c.NombreCliente ?? string.Empty) + " " + (c.ApellidoCliente ?? string.Empty)).Trim(),
                        TipoIdentificacion = c.TipoIdentificacion,
                        CategoriaCliente = categoria,
                        ComprasMes = comprasMes,
                        DescuentoMes = descuento,
                        ComprasTotales = comprasTotales,
                        TotalComprado = totalComprado
                    });
                }

                IEnumerable<ClienteReporteFila> filtradas = todas;
                if (tipoFiltro == 1)
                    filtradas = filtradas.Where(x => x.CategoriaCliente == "Consumidor Final");
                else if (tipoFiltro == 2)
                    filtradas = filtradas.Where(x => x.CategoriaCliente == "Cliente Frecuente");
                else if (tipoFiltro == 3)
                    filtradas = filtradas.Where(x => x.CategoriaCliente == "Cliente Regular");

                if (!string.IsNullOrEmpty(texto))
                {
                    filtradas = filtradas.Where(x =>
                        x.Identificacion.IndexOf(texto, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                        x.NombreCompleto.IndexOf(texto, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                        x.CategoriaCliente.IndexOf(texto, StringComparison.CurrentCultureIgnoreCase) >= 0);
                }

                List<ClienteReporteFila> listaFinal = filtradas
                    .OrderByDescending(x => x.ComprasMes)
                    .ThenByDescending(x => x.TotalComprado)
                    .ThenBy(x => x.NombreCompleto)
                    .ToList();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = listaFinal;
                dataGridView1.ClearSelection();

                int frecuentes = todas.Count(x => x.CategoriaCliente == "Cliente Frecuente");
                int consumidorFinalCount = todas.Count(x => x.CategoriaCliente == "Consumidor Final");
                int regulares = todas.Count(x => x.CategoriaCliente == "Cliente Regular");

                lblResumen.Text = string.Format(
                    CultureInfo.CurrentCulture,
                    "Total clientes: {0:N0}   |   Frecuentes (3+ compras/mes): {1:N0}   |   Regulares: {2:N0}   |   Consumidor Final: {3:N0}   |   Mostrando: {4:N0}",
                    todas.Count,
                    frecuentes,
                    regulares,
                    consumidorFinalCount,
                    listaFinal.Count);
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Reporte de Clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar reporte de clientes:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private sealed class ClienteReporteFila
        {
            public int IDCliente { get; set; }
            public string Identificacion { get; set; }
            public string NombreCompleto { get; set; }
            public string TipoIdentificacion { get; set; }
            public string CategoriaCliente { get; set; }
            public int ComprasMes { get; set; }
            public string DescuentoMes { get; set; }
            public int ComprasTotales { get; set; }
            public decimal TotalComprado { get; set; }
        }
    }
}

