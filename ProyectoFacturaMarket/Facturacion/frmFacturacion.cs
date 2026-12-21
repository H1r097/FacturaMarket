using Controlador;
using Controlador.Facturacion;
using Controlador.Inventario;
using Entidades.Facturacion;
using Entidades.Inventario;
using ProyectoFacturaMarket.Estilos;
using ProyectoFacturaMarket.Reportes;
using ProyectoFacturaMarket.Seguridad;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Facturacion
{
    public partial class frmFacturacion : Form
    {
        private readonly ClienteLN clienteLN = new ClienteLN();
        private readonly ProductoLN productoLN = new ProductoLN();
        private readonly FacturaLN facturaLN = new FacturaLN();
        private readonly List<DetalleFactura> detalles = new List<DetalleFactura>();
        private List<Producto> productos = new List<Producto>();
        private Cliente clienteActual;
        private Producto productoSeleccionado;
        private ResultadoDescuentoFrecuencia descuentoFrecuenciaActual;
        private bool actualizandoCliente;
        private bool actualizandoDescuento;

        public frmFacturacion()
        {
            InitializeComponent();
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.AllowUserToResizeRows = false;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.RowTemplate.Height = 28;
            dgvDetalle.ReadOnly = true;
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.AllowUserToResizeRows = false;
            dgvDetalle.RowHeadersVisible = false;
            dgvDetalle.RowTemplate.Height = 28;
            colProdStock.DefaultCellStyle.Format = "N0";
            colProdPrecio.DefaultCellStyle.Format = "N2";
            colDetCantidad.DefaultCellStyle.Format = "N0";
            colDetPrecio.DefaultCellStyle.Format = "N2";
            colDetSubtotal.DefaultCellStyle.Format = "N2";

            numCantidad.DecimalPlaces = 0;
            numCantidad.Increment = 1m;
            numCantidad.Minimum = 1m;
            numCantidad.Maximum = 1000000m;
            numCantidad.Value = 1m;
            txtPrecioUnitario.ReadOnly = true;
            txtSubtotal.ReadOnly = true;
            txtIva.ReadOnly = true;
            txtTotal.ReadOnly = true;
            txtDescuento.Text = "0.00";
            rbEfectivo.Checked = true;
            actualizandoCliente = true;
            rbConsumidorFinal.Checked = true;
            actualizandoCliente = false;
        }

        private void frmFacturacion_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
            try
            {
                CargarConsumidorFinal();
                CargarProductos();
                CalcularTotales();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarError("iniciar la facturación", ex);
            }
            catch (Exception ex)
            {
                MostrarError("iniciar la facturación", ex);
            }
        }

        private void CargarConsumidorFinal()
        {
            actualizandoCliente = true;
            try
            {
                clienteActual = clienteLN.ObtenerConsumidorFinal();
                MostrarCliente(clienteActual);
                rbConsumidorFinal.Checked = true;
            }
            finally
            {
                actualizandoCliente = false;
            }
        }

        private void MostrarCliente(Cliente cliente)
        {
            clienteActual = cliente;
            txtIdentificacion.Text = cliente == null ? string.Empty : cliente.Identificacion;
            txtNombres.Text = cliente == null ? string.Empty : cliente.NombreCliente;
            txtApellidos.Text = cliente == null ? string.Empty : cliente.ApellidoCliente;

            actualizandoDescuento = true;
            try
            {
                chkDescuentoFrecuente.Checked = false;
                txtDescuento.ReadOnly = false;
                txtDescuento.Text = "0.00";
            }
            finally
            {
                actualizandoDescuento = false;
            }

            ActualizarDescuentoFrecuente();
            CalcularTotales();
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            string identificacion = txtIdentificacion.Text.Trim();
            if (identificacion.Length == 0)
            {
                MessageBox.Show("Ingrese la identificación del cliente.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdentificacion.Focus();
                return;
            }

            try
            {
                Cliente cliente = clienteLN.BuscarPorIdentificacion(identificacion);
                if (cliente != null)
                {
                    MostrarCliente(cliente);
                    return;
                }

                DialogResult registrar = MessageBox.Show(
                    "No existe un cliente con esa identificación. ¿Desea registrarlo con los nombres y apellidos ingresados?",
                    "Registrar cliente", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (registrar != DialogResult.Yes)
                    return;

                Cliente nuevo = new Cliente
                {
                    Identificacion = identificacion,
                    TipoIdentificacion = rbRuc.Checked ? "RUC" : "Cédula",
                    NombreCliente = txtNombres.Text.Trim(),
                    ApellidoCliente = txtApellidos.Text.Trim(),
                    Direccion = string.Empty,
                    Telefono = string.Empty
                };

                nuevo.IDCliente = clienteLN.RegistrarCliente(nuevo);
                MostrarCliente(nuevo);
                MessageBox.Show("El cliente fue registrado y asignado a la factura.", "Cliente registrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Validación de cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("buscar o registrar el cliente", ex);
            }
        }

        private void rbConsumidorFinal_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbConsumidorFinal.Checked || actualizandoCliente)
                return;

            try
            {
                MostrarCliente(clienteLN.ObtenerConsumidorFinal());
            }
            catch (ControladorExcepciones ex)
            {
                MostrarError("cargar Consumidor Final", ex);
            }
            catch (Exception ex)
            {
                MostrarError("cargar Consumidor Final", ex);
            }
        }

        private void CargarProductos()
        {
            productos = productoLN.ListarProductos();
            AplicarFiltroProductos();
        }

        private void txtBuscarProducto_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroProductos();
        }

        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            try
            {
                CargarProductos();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarError("buscar productos", ex);
            }
            catch (Exception ex)
            {
                MostrarError("buscar productos", ex);
            }
        }

        private void AplicarFiltroProductos()
        {
            string texto = txtBuscarProducto.Text.Trim();
            List<ProductoDisponible> filas = productos
                .Where(p => string.IsNullOrEmpty(texto) || p.NombreProducto.IndexOf(texto, StringComparison.CurrentCultureIgnoreCase) >= 0)
                .Select(p => new ProductoDisponible
                {
                    Producto = p,
                    NombreProducto = p.NombreProducto,
                    NombreCategoria = p.Categoria == null ? string.Empty : p.Categoria.NombreCategoria,
                    StockActual = p.StockActual,
                    PrecioVenta = p.PrecioVenta
                })
                .ToList();

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = filas;
            dgvProductos.ClearSelection();
            productoSeleccionado = null;
            txtPrecioUnitario.Clear();
        }

        private void dgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
                return;

            ProductoDisponible fila = dgvProductos.SelectedRows[0].DataBoundItem as ProductoDisponible;
            if (fila == null)
                return;

            productoSeleccionado = fila.Producto;
            txtPrecioUnitario.Text = productoSeleccionado.PrecioVenta.ToString("N2", CultureInfo.CurrentCulture);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                int cantidad = decimal.ToInt32(numCantidad.Value);
                DetalleFactura existente = productoSeleccionado == null
                    ? null
                    : detalles.FirstOrDefault(d => d.IDProducto == productoSeleccionado.IDProducto);
                int cantidadActual = existente == null ? 0 : existente.Cantidad;

                if (!facturaLN.ValidarStockDisponible(productoSeleccionado, cantidadActual, cantidad, out int disponible))
                {
                    MessageBox.Show("Stock máximo disponible para agregar: " + disponible.ToString("N0", CultureInfo.CurrentCulture),
                        "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (existente == null)
                    detalles.Add(new DetalleFactura(productoSeleccionado, cantidad));
                else
                    existente.Cantidad = cantidadActual + cantidad;

                ActualizarGrillaDetalle();
                ActualizarDescuentoFrecuente();
                CalcularTotales();
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Validación de producto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ActualizarGrillaDetalle()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = detalles.Select(d => new DetalleFila
            {
                IDProducto = d.IDProducto,
                Producto = d.Descripcion,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                SubtotalLinea = d.SubtotalLinea
            }).ToList();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una línea de la factura para quitar.", "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DetalleFila fila = dgvDetalle.SelectedRows[0].DataBoundItem as DetalleFila;
            if (fila == null)
                return;

            detalles.RemoveAll(d => d.IDProducto == fila.IDProducto);
            ActualizarGrillaDetalle();
            ActualizarDescuentoFrecuente();
            CalcularTotales();
        }

        private void ActualizarDescuentoFrecuente()
        {
            actualizandoDescuento = true;
            try
            {
                ResultadoDescuentoFrecuencia res = facturaLN.CalcularDescuentoFrecuenciaMensual(clienteActual, detalles, dtpFecha.Value);
                descuentoFrecuenciaActual = res;

                if (res != null && res.AplicaDescuento)
                {
                    string pct = res.PorcentajeDescuento.ToString("0", CultureInfo.CurrentCulture) + "%";
                    chkDescuentoFrecuente.Text = "Aplicar descuento frecuente (" + pct + ")";
                    chkDescuentoFrecuente.Visible = true;

                    lblInfoFrecuente.Text = string.Format(
                        CultureInfo.CurrentCulture,
                        "Compra #{0} del mes · Ahorro: -${1:N2}",
                        res.NumeroCompraEnElMes,
                        res.MontoDescuento);
                    lblInfoFrecuente.Visible = true;

                    if (chkDescuentoFrecuente.Checked)
                    {
                        txtDescuento.ReadOnly = true;
                        txtDescuento.Text = res.MontoDescuento.ToString("N2", CultureInfo.CurrentCulture);
                    }
                    else
                    {
                        txtDescuento.ReadOnly = false;
                    }
                }
                else
                {
                    chkDescuentoFrecuente.Visible = false;
                    lblInfoFrecuente.Visible = false;
                    if (chkDescuentoFrecuente.Checked)
                    {
                        chkDescuentoFrecuente.Checked = false;
                        txtDescuento.Text = "0.00";
                    }
                    txtDescuento.ReadOnly = false;
                }
            }
            catch
            {
                descuentoFrecuenciaActual = null;
                chkDescuentoFrecuente.Visible = false;
                lblInfoFrecuente.Visible = false;
                chkDescuentoFrecuente.Checked = false;
                txtDescuento.ReadOnly = false;
            }
            finally
            {
                actualizandoDescuento = false;
            }
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            ActualizarDescuentoFrecuente();
            CalcularTotales();
        }

        private void chkDescuentoFrecuente_CheckedChanged(object sender, EventArgs e)
        {
            if (actualizandoDescuento)
                return;

            actualizandoDescuento = true;
            try
            {
                ResultadoDescuentoFrecuencia res = facturaLN.CalcularDescuentoFrecuenciaMensual(clienteActual, detalles, dtpFecha.Value);
                descuentoFrecuenciaActual = res;

                if (chkDescuentoFrecuente.Checked && res != null && res.AplicaDescuento)
                {
                    txtDescuento.ReadOnly = true;
                    txtDescuento.Text = res.MontoDescuento.ToString("N2", CultureInfo.CurrentCulture);
                }
                else
                {
                    chkDescuentoFrecuente.Checked = false;
                    txtDescuento.ReadOnly = false;
                    txtDescuento.Text = "0.00";
                }
            }
            finally
            {
                actualizandoDescuento = false;
            }

            CalcularTotales();
        }

        private void txtDescuento_TextChanged(object sender, EventArgs e)
        {
            if (!actualizandoDescuento)
                CalcularTotales();
        }

        private void CalcularTotales()
        {
            Factura sinDescuento = facturaLN.CalcularTotales(detalles, 0m);
            txtSubtotal.Text = (sinDescuento.Subtotal0 + sinDescuento.Subtotal15).ToString("N2", CultureInfo.CurrentCulture);
            txtIva.Text = sinDescuento.TotalIva.ToString("N2", CultureInfo.CurrentCulture);

            decimal descuento = 0m;
            if (!string.IsNullOrWhiteSpace(txtDescuento.Text) &&
                !decimal.TryParse(txtDescuento.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out descuento))
            {
                txtTotal.Text = "--";
                ActualizarTarjetaResumen(null);
                return;
            }

            try
            {
                Factura totales = facturaLN.CalcularTotales(detalles, descuento);
                txtTotal.Text = totales.TotalPagar.ToString("N2", CultureInfo.CurrentCulture);
                ActualizarTarjetaResumen(totales);
            }
            catch (ControladorExcepciones)
            {
                txtTotal.Text = "--";
                ActualizarTarjetaResumen(null);
            }
        }

        private void ActualizarTarjetaResumen(Factura totales)
        {
            lblResumenTotalValor.Text = totales == null
                ? "--"
                : "$" + totales.TotalPagar.ToString("N2", CultureInfo.CurrentCulture);

            int lineas = detalles.Count;
            int unidades = detalles.Sum(d => d.Cantidad);
            lblResumenArticulos.Text = string.Format(
                CultureInfo.CurrentCulture,
                "Artículos: {0:N0} ({1:N0} uds.)",
                lineas,
                unidades);

            if (descuentoFrecuenciaActual != null && descuentoFrecuenciaActual.AplicaDescuento)
            {
                string pct = descuentoFrecuenciaActual.PorcentajeDescuento.ToString("0", CultureInfo.CurrentCulture) + "%";
                string estado = chkDescuentoFrecuente.Checked ? "aplicado" : "disponible";
                lblResumenDescuento.Text = "Descuento frecuente: " + pct + " (" + estado + ")";
            }
            else
            {
                lblResumenDescuento.Text = "Descuento frecuente: 0%";
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            detalles.Clear();
            ActualizarGrillaDetalle();
            chkDescuentoFrecuente.Checked = false;
            txtDescuento.Text = "0.00";
            txtBuscarProducto.Clear();
            numCantidad.Value = 1m;
            productoSeleccionado = null;
            txtPrecioUnitario.Clear();

            try
            {
                CargarConsumidorFinal();
                CargarProductos();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarError("preparar una nueva factura", ex);
            }
            catch (Exception ex)
            {
                MostrarError("preparar una nueva factura", ex);
            }

            CalcularTotales();
        }

        private void btnImprimirFactura_Click(object sender, EventArgs e)
        {
            decimal descuento = 0m;
            if (chkDescuentoFrecuente.Checked)
            {
                ResultadoDescuentoFrecuencia res = facturaLN.CalcularDescuentoFrecuenciaMensual(clienteActual, detalles, dtpFecha.Value);
                descuento = res != null && res.AplicaDescuento ? res.MontoDescuento : 0m;
            }
            else if (!string.IsNullOrWhiteSpace(txtDescuento.Text) &&
                !decimal.TryParse(txtDescuento.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out descuento))
            {
                MessageBox.Show("Revise el descuento; debe ser un número válido.", "Descuento inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescuento.Focus();
                return;
            }

            try
            {
                Factura factura = new Factura
                {
                    FechaFactura = DateTime.Now,
                    IdCliente = clienteActual == null ? 0 : clienteActual.IDCliente,
                    Cliente = clienteActual,
                    IdUsuario = SesionUsuario.IDUsuario,
                    Usuario = new Entidades.Seguridad.Usuario
                    {
                        IDUsuario = SesionUsuario.IDUsuario,
                        NombreUsuario = SesionUsuario.NombreUsuario
                    },
                    Descuento = descuento,
                    Detalles = new List<DetalleFactura>(detalles)
                };

                // 1. Registrar factura y descontar stock de forma transaccional
                facturaLN.RegistrarFactura(factura, factura.Detalles);

                // 2. Generar y abrir el comprobante PDF inmediatamente
                try
                {
                    FacturaPdfHelper.GenerarYAbrir(factura, factura.Detalles);
                }
                catch (Exception exPdf)
                {
                    MessageBox.Show("La factura " + factura.NumeroFactura + " se registró correctamente, pero no se pudo abrir el PDF automáticamente:\r\n" + exPdf.Message,
                        "Factura registrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                MessageBox.Show("La factura " + factura.NumeroFactura + " se registró e imprimió correctamente.",
                    "Venta registrada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnLimpiar_Click(this, EventArgs.Empty);
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "No se pudo registrar la factura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("registrar e imprimir la factura", ex);
            }
        }

        private static void MostrarError(string operacion, Exception ex)
        {
            MessageBox.Show("No fue posible " + operacion + ":\r\n" + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private sealed class ProductoDisponible
        {
            public Producto Producto { get; set; }
            public string NombreProducto { get; set; }
            public string NombreCategoria { get; set; }
            public int StockActual { get; set; }
            public decimal PrecioVenta { get; set; }
        }

        private sealed class DetalleFila
        {
            public int IDProducto { get; set; }
            public string Producto { get; set; }
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public decimal SubtotalLinea { get; set; }
        }
    }
}
