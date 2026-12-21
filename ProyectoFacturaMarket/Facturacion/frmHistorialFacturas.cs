using Controlador;
using Controlador.Facturacion;
using Entidades.Facturacion;
using ProyectoFacturaMarket.Estilos;
using ProyectoFacturaMarket.Reportes;
using ProyectoFacturaMarket.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Facturacion
{
    public partial class frmHistorialFacturas : Form
    {
        private readonly FacturaLN facturaLN = new FacturaLN();

        public frmHistorialFacturas()
        {
            InitializeComponent();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            colFecha.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            colSubtotal.DefaultCellStyle.Format = "N2";
            colDescuento.DefaultCellStyle.Format = "N2";
            colIva.DefaultCellStyle.Format = "N2";
            colTotal.DefaultCellStyle.Format = "N2";
        }

        private void frmHistorialFacturas_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
            bool esAdmin = SesionUsuario.EsAdmin;
            toolStripSeparator2.Visible = esAdmin;
            toolStripButton3.Visible = esAdmin;
            toolStripButton3.Enabled = esAdmin;

            ListarFacturas();
        }

        private void ListarFacturas(string filtro = "")
        {
            try
            {
                List<Factura> facturas = facturaLN.ListarFacturas(filtro);
                List<FacturaFila> filas = facturas.Select(f => new FacturaFila
                {
                    Factura = f,
                    IDFactura = f.IDFactura,
                    NumeroFactura = f.NumeroFactura,
                    FechaFactura = f.FechaFactura,
                    Identificacion = f.Cliente == null ? string.Empty : f.Cliente.Identificacion,
                    NombreCliente = f.Cliente == null ? string.Empty : f.Cliente.NombreCliente,
                    Vendedor = f.Usuario == null ? string.Empty : f.Usuario.NombreUsuario,
                    Subtotal = f.Subtotal0 + f.Subtotal15,
                    Descuento = f.Descuento,
                    TotalIva = f.TotalIva,
                    TotalPagar = f.TotalPagar
                }).ToList();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = filas;
                dataGridView1.ClearSelection();
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Historial de Facturas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar facturas:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Factura ObtenerFacturaSeleccionada()
        {
            if (dataGridView1.CurrentRow == null)
                return null;

            FacturaFila fila = dataGridView1.CurrentRow.DataBoundItem as FacturaFila;
            return fila == null ? null : fila.Factura;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ListarFacturas(textBox1.Text.Trim());
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            AbrirDetalleSeleccionado();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                AbrirDetalleSeleccionado();
        }

        private void AbrirDetalleSeleccionado()
        {
            Factura factura = ObtenerFacturaSeleccionada();
            if (factura == null)
            {
                MessageBox.Show("Seleccione una factura para ver su detalle.", "Historial de Facturas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (frmDetalleFactura frm = new frmDetalleFactura(factura))
            {
                frm.ShowDialog(this);
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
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
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Factura PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el comprobante PDF:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (!SesionUsuario.EsAdmin)
            {
                MessageBox.Show("Solo un Administrador puede eliminar facturas.", "Permiso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Factura factura = ObtenerFacturaSeleccionada();
            if (factura == null)
            {
                MessageBox.Show("Seleccione una factura para eliminar.", "Eliminar Factura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Desea eliminar permanentemente la factura " + factura.NumeroFactura + "?\r\n\r\n" +
                "Esta acción devolverá las cantidades vendidas al stock del inventario y eliminará la factura y su detalle.",
                "Confirmar eliminación de factura",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                if (facturaLN.EliminarFactura(factura.IDFactura))
                {
                    MessageBox.Show("La factura " + factura.NumeroFactura + " fue eliminada y el stock fue restaurado correctamente.",
                        "Factura eliminada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ListarFacturas(textBox1.Text.Trim());
                }
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Eliminar Factura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la factura:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class FacturaFila
        {
            public Factura Factura { get; set; }
            public int IDFactura { get; set; }
            public string NumeroFactura { get; set; }
            public DateTime FechaFactura { get; set; }
            public string Identificacion { get; set; }
            public string NombreCliente { get; set; }
            public string Vendedor { get; set; }
            public decimal Subtotal { get; set; }
            public decimal Descuento { get; set; }
            public decimal TotalIva { get; set; }
            public decimal TotalPagar { get; set; }
        }
    }
}
