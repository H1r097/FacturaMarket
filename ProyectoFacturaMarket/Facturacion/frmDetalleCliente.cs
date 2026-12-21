using Controlador;
using Controlador.Facturacion;
using Entidades.Facturacion;
using ProyectoFacturaMarket.Estilos;
using ProyectoFacturaMarket.Reportes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Facturacion
{
    public partial class frmDetalleCliente : Form
    {
        private readonly FacturaLN facturaLN = new FacturaLN();
        private readonly Cliente cliente;

        public frmDetalleCliente()
        {
            InitializeComponent();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public frmDetalleCliente(Cliente clienteSeleccionado) : this()
        {
            cliente = clienteSeleccionado;
            colFecha.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            colSubtotal.DefaultCellStyle.Format = "N2";
            colDescuento.DefaultCellStyle.Format = "N2";
            colIva.DefaultCellStyle.Format = "N2";
            colTotal.DefaultCellStyle.Format = "N2";
        }

        private void frmDetalleCliente_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
            if (cliente == null)
                return;

            string nombreCompleto = ((cliente.NombreCliente ?? string.Empty) + " " + (cliente.ApellidoCliente ?? string.Empty)).Trim();
            lblTitulo.Text = "Compras del Cliente — " + nombreCompleto;

            string direccion = string.IsNullOrWhiteSpace(cliente.Direccion) ? "No registrada" : cliente.Direccion.Trim();
            string telefono = string.IsNullOrWhiteSpace(cliente.Telefono) ? "No registrado" : cliente.Telefono.Trim();

            lblDatosCliente.Text =
                "Identificación: " + cliente.Identificacion + " (" + cliente.TipoIdentificacion + ")" +
                "   |   Teléfono: " + telefono +
                "   |   Dirección: " + direccion;

            CargarHistorial();
        }

        private void CargarHistorial()
        {
            try
            {
                DateTime hoy = DateTime.Now;
                List<Factura> facturasCliente = facturaLN.ListarFacturas()
                    .Where(f => f.IdCliente == cliente.IDCliente)
                    .OrderByDescending(f => f.FechaFactura)
                    .ThenByDescending(f => f.IDFactura)
                    .ToList();

                int totalCompras = facturasCliente.Count;
                int comprasMes = facturasCliente.Count(f => f.FechaFactura.Year == hoy.Year && f.FechaFactura.Month == hoy.Month);
                decimal totalGastado = facturasCliente.Sum(f => f.TotalPagar);

                bool esConsumidorFinal = string.Equals(
                    (cliente.Identificacion ?? string.Empty).Trim(),
                    ClienteLN.IdentificacionConsumidorFinal,
                    StringComparison.OrdinalIgnoreCase);

                string clasificacion;
                if (esConsumidorFinal)
                {
                    clasificacion = "Consumidor Final";
                    lblClasificacionValor.ForeColor = Color.DimGray;
                }
                else if (comprasMes >= FacturaLN.CompraMinimaTramo2)
                {
                    clasificacion = "Cliente Frecuente (" + FacturaLN.PorcentajeTramo2.ToString("0") + "% desc.)";
                    lblClasificacionValor.ForeColor = Color.DarkGreen;
                }
                else if (comprasMes >= FacturaLN.CompraMinimaTramo1)
                {
                    clasificacion = "Cliente Frecuente (" + FacturaLN.PorcentajeTramo1.ToString("0") + "% desc.)";
                    lblClasificacionValor.ForeColor = Color.DarkGreen;
                }
                else
                {
                    clasificacion = "Cliente Regular";
                    lblClasificacionValor.ForeColor = Color.SteelBlue;
                }

                lblTotalComprasValor.Text = totalCompras.ToString("N0", CultureInfo.CurrentCulture);
                lblComprasMesValor.Text = comprasMes.ToString("N0", CultureInfo.CurrentCulture);
                lblTotalGastadoValor.Text = "$" + totalGastado.ToString("N2", CultureInfo.CurrentCulture);
                lblClasificacionValor.Text = clasificacion;

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = facturasCliente.Select(f => new FacturaClienteFila
                {
                    Factura = f,
                    IDFactura = f.IDFactura,
                    NumeroFactura = f.NumeroFactura,
                    FechaFactura = f.FechaFactura,
                    Vendedor = f.Usuario == null ? string.Empty : f.Usuario.NombreUsuario,
                    Subtotal = f.Subtotal0 + f.Subtotal15,
                    Descuento = f.Descuento,
                    TotalIva = f.TotalIva,
                    TotalPagar = f.TotalPagar
                }).ToList();
                dataGridView1.ClearSelection();
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Historial del Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar compras del cliente:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Factura ObtenerFacturaSeleccionada()
        {
            if (dataGridView1.CurrentRow == null)
                return null;

            FacturaClienteFila fila = dataGridView1.CurrentRow.DataBoundItem as FacturaClienteFila;
            return fila == null ? null : fila.Factura;
        }

        private void AbrirDetalleFactura()
        {
            Factura factura = ObtenerFacturaSeleccionada();
            if (factura == null)
            {
                MessageBox.Show("Seleccione una factura para consultar su detalle.", "Compras del Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (frmDetalleFactura frm = new frmDetalleFactura(factura))
            {
                frm.ShowDialog(this);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                AbrirDetalleFactura();
        }

        private void btnVerDetalle_Click(object sender, EventArgs e)
        {
            AbrirDetalleFactura();
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            Factura factura = ObtenerFacturaSeleccionada();
            if (factura == null)
            {
                MessageBox.Show("Seleccione una factura para generar su comprobante PDF.", "Factura PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                List<DetalleFactura> detalles = facturaLN.ListarDetallesPorFactura(factura.IDFactura);
                factura.Detalles = detalles;
                FacturaPdfHelper.GenerarYAbrir(factura, detalles);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el comprobante PDF:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private sealed class FacturaClienteFila
        {
            public Factura Factura { get; set; }
            public int IDFactura { get; set; }
            public string NumeroFactura { get; set; }
            public DateTime FechaFactura { get; set; }
            public string Vendedor { get; set; }
            public decimal Subtotal { get; set; }
            public decimal Descuento { get; set; }
            public decimal TotalIva { get; set; }
            public decimal TotalPagar { get; set; }
        }
    }
}

