using Controlador;
using Controlador.Facturacion;
using Controlador.Seguridad;
using Entidades.Facturacion;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Reportes
{
    public partial class frmReporteVentas : Form
    {
        private readonly FacturaLN facturaLN = new FacturaLN();
        private readonly UsuarioLN usuarioLN = new UsuarioLN();
        private bool inicializando;

        public frmReporteVentas()
        {
            InitializeComponent();
            colFacturas.DefaultCellStyle.Format = "N0";
            colSubtotal.DefaultCellStyle.Format = "N2";
            colIva.DefaultCellStyle.Format = "N2";
            colDescuentos.DefaultCellStyle.Format = "N2";
            colTotalVendido.DefaultCellStyle.Format = "N2";

            inicializando = true;
            cmbPeriodo.SelectedIndex = 0; // Semanal
            dtpReferencia.Value = DateTime.Today;
            inicializando = false;
        }

        private void frmReporteVentas_Load(object sender, EventArgs e)
        {
            CargarReporte();
        }

        private void CargarReporte()
        {
            try
            {
                DateTime referencia = dtpReferencia.Value.Date;
                DateTime inicio;
                DateTime finExclusivo;
                string textoPeriodo;

                if (cmbPeriodo.SelectedIndex == 0)
                {
                    // Semanal: ultimos 7 dias (incluyendo fecha de referencia)
                    inicio = referencia.AddDays(-6);
                    finExclusivo = referencia.AddDays(1);
                    textoPeriodo = "Semanal (" + inicio.ToString("dd/MM/yyyy") + " al " + referencia.ToString("dd/MM/yyyy") + ")";
                }
                else
                {
                    // Mensual: mes calendario de la fecha de referencia
                    inicio = new DateTime(referencia.Year, referencia.Month, 1);
                    finExclusivo = inicio.AddMonths(1);
                    textoPeriodo = "Mensual (" + inicio.ToString("MMMM yyyy", CultureInfo.CurrentCulture) + ")";
                }

                List<Usuario> usuarios = usuarioLN.ListarUsuarios();
                List<Factura> facturasPeriodo = facturaLN.ListarFacturas()
                    .Where(f => f.FechaFactura >= inicio && f.FechaFactura < finExclusivo)
                    .ToList();

                Dictionary<int, Usuario> mapaUsuarios = usuarios.ToDictionary(u => u.IDUsuario);
                HashSet<int> idsInvolucrados = new HashSet<int>(
                    usuarios.Where(u =>
                            string.Equals(u.Rol, "Administrador", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(u.Rol, "Cajero", StringComparison.OrdinalIgnoreCase))
                        .Select(u => u.IDUsuario));

                foreach (Factura f in facturasPeriodo)
                    idsInvolucrados.Add(f.IdUsuario);

                string filtro = textBox1.Text.Trim();
                List<VentaEmpleadoFila> filas = new List<VentaEmpleadoFila>();

                foreach (int idUsuario in idsInvolucrados)
                {
                    List<Factura> ventasUsuario = facturasPeriodo.Where(f => f.IdUsuario == idUsuario).ToList();
                    Usuario usr = mapaUsuarios.ContainsKey(idUsuario) ? mapaUsuarios[idUsuario] : null;
                    Factura muestra = ventasUsuario.FirstOrDefault();

                    string nombre = usr != null
                        ? usr.NombreUsuario
                        : (muestra != null && muestra.Usuario != null ? muestra.Usuario.NombreUsuario : "Usuario #" + idUsuario);
                    string username = usr != null ? usr.Username : "-";
                    string rol = usr != null ? usr.Rol : "-";

                    if (!string.IsNullOrEmpty(filtro) &&
                        nombre.IndexOf(filtro, StringComparison.CurrentCultureIgnoreCase) < 0 &&
                        username.IndexOf(filtro, StringComparison.CurrentCultureIgnoreCase) < 0 &&
                        rol.IndexOf(filtro, StringComparison.CurrentCultureIgnoreCase) < 0)
                    {
                        continue;
                    }

                    filas.Add(new VentaEmpleadoFila
                    {
                        IDUsuario = idUsuario,
                        NombreUsuario = nombre,
                        Username = username,
                        Rol = rol,
                        FacturasEmitidas = ventasUsuario.Count,
                        Subtotal = ventasUsuario.Sum(f => f.Subtotal0 + f.Subtotal15),
                        TotalIva = ventasUsuario.Sum(f => f.TotalIva),
                        Descuentos = ventasUsuario.Sum(f => f.Descuento),
                        TotalVendido = ventasUsuario.Sum(f => f.TotalPagar)
                    });
                }

                filas = filas
                    .OrderByDescending(x => x.TotalVendido)
                    .ThenBy(x => x.NombreUsuario)
                    .ToList();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = filas;
                dataGridView1.ClearSelection();

                int totalFacturas = filas.Sum(x => x.FacturasEmitidas);
                decimal totalVendido = filas.Sum(x => x.TotalVendido);
                decimal totalDescuentos = filas.Sum(x => x.Descuentos);

                lblResumen.Text = string.Format(
                    CultureInfo.CurrentCulture,
                    "Periodo: {0}   |   Empleados: {1:N0}   |   Facturas: {2:N0}   |   Descuentos: ${3:N2}   |   Total Generado: ${4:N2}",
                    textoPeriodo,
                    filas.Count,
                    totalFacturas,
                    totalDescuentos,
                    totalVendido);
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Reporte de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar reporte de ventas:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private sealed class VentaEmpleadoFila
        {
            public int IDUsuario { get; set; }
            public string NombreUsuario { get; set; }
            public string Username { get; set; }
            public string Rol { get; set; }
            public int FacturasEmitidas { get; set; }
            public decimal Subtotal { get; set; }
            public decimal TotalIva { get; set; }
            public decimal Descuentos { get; set; }
            public decimal TotalVendido { get; set; }
        }
    }
}

