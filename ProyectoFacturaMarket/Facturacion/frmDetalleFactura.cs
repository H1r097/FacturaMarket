using Controlador;
using Controlador.Facturacion;
using Entidades.Facturacion;
using ProyectoFacturaMarket.Estilos;
using ProyectoFacturaMarket.Reportes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Facturacion
{
    public partial class frmDetalleFactura : Form
    {
        private readonly FacturaLN facturaLN = new FacturaLN();
        private readonly Factura factura;
        private List<DetalleFactura> detalles = new List<DetalleFactura>();

        public frmDetalleFactura()
        {
            InitializeComponent();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public frmDetalleFactura(Factura facturaSeleccionada) : this()
        {
            factura = facturaSeleccionada;
            colCantidad.DefaultCellStyle.Format = "N0";
            colPrecioUnitario.DefaultCellStyle.Format = "N2";
            colSubtotalLinea.DefaultCellStyle.Format = "N2";
        }

        private void frmDetalleFactura_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
            if (factura == null)
                return;

            lblTitulo.Text = "Detalle de Factura — " + factura.NumeroFactura;
            string clienteNombre = factura.Cliente == null ? "Consumidor Final" : factura.Cliente.NombreCliente;
            string clienteId = factura.Cliente == null ? string.Empty : factura.Cliente.Identificacion;
            string vendedor = factura.Usuario == null ? string.Empty : factura.Usuario.NombreUsuario;

            lblInfoCabecera.Text =
                "Cliente: " + clienteNombre +
                " (" + clienteId + ")   |   Fecha: " + factura.FechaFactura.ToString("dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture) +
                "   |   Atendido por: " + vendedor;

            lblResumenTotales.Text = string.Format(
                CultureInfo.CurrentCulture,
                "SubTotal 0%: ${0:N2}  |  SubTotal 15%: ${1:N2}  |  IVA (15%): ${2:N2}  |  Descuento: ${3:N2}  |  Total: ${4:N2}",
                factura.Subtotal0,
                factura.Subtotal15,
                factura.TotalIva,
                factura.Descuento,
                factura.TotalPagar);

            CargarDetalles();
        }

        private void CargarDetalles()
        {
            try
            {
                detalles = facturaLN.ListarDetallesPorFactura(factura.IDFactura);
                factura.Detalles = detalles;

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = detalles.Select(d => new DetalleVista
                {
                    IDProducto = d.IDProducto,
                    Descripcion = d.Descripcion,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    TarifaIva = d.AplicaIva ? "15%" : "0%",
                    SubtotalLinea = d.SubtotalLinea
                }).ToList();
                dataGridView1.ClearSelection();
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Detalle de Factura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar detalle de factura:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            if (factura == null)
                return;

            try
            {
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

        private sealed class DetalleVista
        {
            public int IDProducto { get; set; }
            public string Descripcion { get; set; }
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public string TarifaIva { get; set; }
            public decimal SubtotalLinea { get; set; }
        }
    }
}

