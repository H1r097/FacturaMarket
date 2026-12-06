using Controlador;
using Controlador.Facturacion;
using Controlador.Inventario;
using Entidades.Facturacion;
using Entidades.Inventario;
using ProyectoFacturaMarket_Web.Inventario;
using ProyectoFacturaMarket_Web.Seguridad;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFacturaMarket_Web.Facturacion
{
    public partial class Facturacion : Page
    {
        private const string ClaveCarrito = "CarritoFactura";
        private const string ClaveCliente = "ClienteFactura";
        private const string ClaveUltimaFactura = "UltimaFacturaEmitida";

        private readonly ClienteLN clienteLN = new ClienteLN();
        private readonly ProductoLN productoLN = new ProductoLN();
        private readonly FacturaLN facturaLN = new FacturaLN();

        private List<DetalleFactura> Carrito
        {
            get
            {
                List<DetalleFactura> lista = Session[ClaveCarrito] as List<DetalleFactura>;
                if (lista == null)
                {
                    lista = new List<DetalleFactura>();
                    Session[ClaveCarrito] = lista;
                }
                return lista;
            }
            set => Session[ClaveCarrito] = value;
        }

        private Cliente ClienteActual
        {
            get => Session[ClaveCliente] as Cliente;
            set => Session[ClaveCliente] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlRequiereCuenta.Visible = !SesionWeb.EstaAutenticado;
            btnGuardarFactura.Enabled = SesionWeb.EstaAutenticado;
            pnlFacturasRecientes.Visible = SesionWeb.EsAdmin;
            AplicarCandadoDescuento();

            if (!IsPostBack)
            {
                CargarClienteInicial();
                EnlazarCarritoYTotales(desdeCheckOActualizacionCarrito: true);

                if (SesionWeb.EsAdmin)
                    CargarFacturasRecientes();
            }
        }

        private void AplicarCandadoDescuento()
        {
            bool esAdmin = SesionWeb.EsAdmin;
            txtDescuento.Enabled = esAdmin;
            txtDescuento.ReadOnly = !esAdmin;
            btnAplicarDescuento.Enabled = esAdmin;
            btnAplicarDescuento.Visible = esAdmin;
        }

        private void CargarClienteInicial()
        {
            try
            {
                if (SesionWeb.EstaAutenticado && !string.IsNullOrWhiteSpace(SesionWeb.UsuarioActual.Cedula))
                {
                    Cliente clienteUsuario = clienteLN.BuscarPorIdentificacion(SesionWeb.UsuarioActual.Cedula);
                    if (clienteUsuario != null)
                    {
                        MostrarCliente(clienteUsuario);
                        btnRegistrarCliente.Visible = false;
                        return;
                    }
                }

                if (ClienteActual != null && ClienteActual.IDCliente > 0)
                {
                    MostrarCliente(ClienteActual);
                    btnRegistrarCliente.Visible = false;
                    return;
                }

                CargarConsumidorFinal();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        private void CargarConsumidorFinal()
        {
            try
            {
                Cliente cf = clienteLN.ObtenerConsumidorFinal();
                MostrarCliente(cf);
                btnRegistrarCliente.Visible = false;
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        private void MostrarCliente(Cliente cliente)
        {
            ClienteActual = cliente;
            txtIdentificacion.Text = cliente == null ? string.Empty : cliente.Identificacion;
            txtNombreCliente.Text = cliente == null ? string.Empty : cliente.NombreCliente;
            txtApellidoCliente.Text = cliente == null ? string.Empty : cliente.ApellidoCliente;
        }

        private void CargarFacturasRecientes()
        {
            try
            {
                gvFacturasRecientes.DataSource = facturaLN.ListarFacturas().Take(10).ToList();
                gvFacturasRecientes.DataBind();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        private void EnlazarCarritoYTotales(bool desdeCheckOActualizacionCarrito = true)
        {
            List<DetalleFactura> carrito = Carrito;
            gvCarrito.DataSource = carrito;
            gvCarrito.DataBind();
            lblCantidadLineas.Text = carrito.Count.ToString();

            ResultadoDescuentoFrecuencia frecuencia = facturaLN.CalcularDescuentoFrecuenciaMensual(ClienteActual, carrito);
            if (frecuencia.AplicaDescuento)
            {
                pnlCheckDescuentoFrecuente.Visible = true;
                chkAplicarDescuentoFrecuente.Text = " " + frecuencia.TextoCheckbox;
            }
            else
            {
                pnlCheckDescuentoFrecuente.Visible = false;
                chkAplicarDescuentoFrecuente.Checked = false;
            }

            decimal descuento = 0m;
            if (!SesionWeb.EsAdmin)
            {
                descuento = (frecuencia.AplicaDescuento && chkAplicarDescuentoFrecuente.Checked)
                    ? frecuencia.MontoDescuento
                    : 0m;
                txtDescuento.Text = descuento.ToString("N2", CultureInfo.CurrentCulture);
            }
            else if (desdeCheckOActualizacionCarrito)
            {
                descuento = (frecuencia.AplicaDescuento && chkAplicarDescuentoFrecuente.Checked)
                    ? frecuencia.MontoDescuento
                    : 0m;
                txtDescuento.Text = descuento.ToString("N2", CultureInfo.CurrentCulture);
            }
            else
            {
                decimal.TryParse(txtDescuento.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out descuento);
            }

            try
            {
                Factura totales = facturaLN.CalcularTotales(carrito, descuento);
                decimal subtotalGeneral = totales.Subtotal0 + totales.Subtotal15;
                lblSubtotal.Text = subtotalGeneral.ToString("N2", CultureInfo.CurrentCulture);
                lblTotalPagar.Text = totales.TotalPagar.ToString("N2", CultureInfo.CurrentCulture);
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }

            SiteMaster master = Master as SiteMaster;
            master?.ActualizarContadorCarrito();
        }

        protected void chkAplicarDescuentoFrecuente_CheckedChanged(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            EnlazarCarritoYTotales(desdeCheckOActualizacionCarrito: true);
        }

        protected void btnConsumidorFinal_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            chkAplicarDescuentoFrecuente.Checked = false;
            CargarConsumidorFinal();
            EnlazarCarritoYTotales(desdeCheckOActualizacionCarrito: true);
        }

        protected void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            chkAplicarDescuentoFrecuente.Checked = false;
            try
            {
                Cliente cliente = clienteLN.BuscarPorIdentificacion(txtIdentificacion.Text);
                if (cliente != null)
                {
                    MostrarCliente(cliente);
                    btnRegistrarCliente.Visible = false;
                    MostrarMensaje("Cliente encontrado y asignado a la factura.", true);
                }
                else
                {
                    ClienteActual = null;
                    txtNombreCliente.Text = string.Empty;
                    txtApellidoCliente.Text = string.Empty;
                    btnRegistrarCliente.Visible = true;
                    MostrarMensaje("Cliente no encontrado. Ingresa nombres y apellidos y pulsa 'Registrar'.", false);
                }
                EnlazarCarritoYTotales(desdeCheckOActualizacionCarrito: true);
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        protected void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            chkAplicarDescuentoFrecuente.Checked = false;
            try
            {
                string id = txtIdentificacion.Text.Trim();
                Cliente nuevo = new Cliente
                {
                    Identificacion = id,
                    TipoIdentificacion = id.Length == 13 ? "RUC" : "Cédula",
                    NombreCliente = txtNombreCliente.Text,
                    ApellidoCliente = txtApellidoCliente.Text,
                    Direccion = string.Empty,
                    Telefono = string.Empty
                };

                nuevo.IDCliente = clienteLN.RegistrarCliente(nuevo);
                MostrarCliente(nuevo);
                btnRegistrarCliente.Visible = false;
                MostrarMensaje("Cliente registrado y asignado a la factura.", true);
                EnlazarCarritoYTotales(desdeCheckOActualizacionCarrito: true);
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        protected void gvCarrito_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            pnlMensaje.Visible = false;
            int idProducto = Convert.ToInt32(e.CommandArgument);
            List<DetalleFactura> carrito = Carrito;
            DetalleFactura item = carrito.FirstOrDefault(d => d.IDProducto == idProducto);

            if (item == null)
                return;

            if (e.CommandName == "QuitarItem")
            {
                carrito.Remove(item);
            }
            else if (e.CommandName == "RestarCantidad")
            {
                if (item.Cantidad <= 1m)
                    carrito.Remove(item);
                else
                    item.Cantidad -= 1m;
            }
            else if (e.CommandName == "SumarCantidad")
            {
                try
                {
                    Producto producto = productoLN.ObtenerPorId(idProducto);
                    if (producto == null)
                    {
                        MostrarMensaje("El producto ya no está disponible.", false);
                        return;
                    }

                    if (!facturaLN.ValidarStockDisponible(producto, item.Cantidad, 1m, out decimal disponible))
                    {
                        MostrarMensaje("No hay más stock disponible para " + producto.NombreProducto + " (disponible adicional: " + disponible.ToString("N0", CultureInfo.CurrentCulture) + ").", false);
                        return;
                    }

                    item.Cantidad += 1m;
                }
                catch (ControladorExcepciones ex)
                {
                    MostrarMensaje(ex.Message, false);
                    return;
                }
            }

            Carrito = carrito;
            EnlazarCarritoYTotales(desdeCheckOActualizacionCarrito: true);
        }

        protected void btnAplicarDescuento_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            if (!SesionWeb.EsAdmin)
            {
                EnlazarCarritoYTotales(desdeCheckOActualizacionCarrito: true);
                return;
            }
            chkAplicarDescuentoFrecuente.Checked = false;
            EnlazarCarritoYTotales(desdeCheckOActualizacionCarrito: false);
        }

        protected void btnNuevaFactura_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            pnlFacturaEmitida.Visible = false;
            chkAplicarDescuentoFrecuente.Checked = false;
            Carrito = new List<DetalleFactura>();
            txtDescuento.Text = "0.00";
            CargarClienteInicial();
            EnlazarCarritoYTotales(desdeCheckOActualizacionCarrito: true);
        }

        protected void btnGuardarFactura_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            pnlFacturaEmitida.Visible = false;

            if (!SesionWeb.EstaAutenticado)
            {
                MostrarMensaje("Inicia sesión o crea tu cuenta de cliente antes de emitir la factura.", false);
                return;
            }

            ResultadoDescuentoFrecuencia frecuencia = facturaLN.CalcularDescuentoFrecuenciaMensual(ClienteActual, Carrito);
            decimal descuento = 0m;
            if (SesionWeb.EsAdmin && !chkAplicarDescuentoFrecuente.Checked)
            {
                if (!decimal.TryParse(txtDescuento.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out descuento))
                {
                    MostrarMensaje("Ingrese un descuento numérico válido.", false);
                    return;
                }
            }
            else if (frecuencia.AplicaDescuento && chkAplicarDescuentoFrecuente.Checked)
            {
                descuento = frecuencia.MontoDescuento;
            }
            else
            {
                descuento = 0m;
            }

            try
            {
                Factura factura = new Factura
                {
                    FechaFactura = DateTime.Now,
                    IdCliente = ClienteActual == null ? 0 : ClienteActual.IDCliente,
                    Cliente = ClienteActual,
                    IdUsuario = SesionWeb.UsuarioActual.IDUsuario,
                    Descuento = descuento,
                    Detalles = new List<DetalleFactura>(Carrito)
                };

                facturaLN.RegistrarFactura(factura, factura.Detalles);

                // Guardar comprobante en sesion para descarga directa en PDF
                Session[ClaveUltimaFactura] = factura;
                lblNumeroEmitido.Text = factura.NumeroFactura;
                lblDescuentoEmitido.Text = factura.Descuento.ToString("N2", CultureInfo.CurrentCulture);
                lblTotalEmitido.Text = factura.TotalPagar.ToString("N2", CultureInfo.CurrentCulture);
                hlDescargarPdf.NavigateUrl = "~/Facturacion/DescargarComprobante.aspx?id=" + factura.IDFactura;
                pnlFacturaEmitida.Visible = true;

                chkAplicarDescuentoFrecuente.Checked = false;
                Carrito = new List<DetalleFactura>();
                txtDescuento.Text = "0.00";
                CargarClienteInicial();
                EnlazarCarritoYTotales(desdeCheckOActualizacionCarrito: true);

                if (SesionWeb.EsAdmin)
                    CargarFacturasRecientes();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error inesperado al emitir la factura: " + ex.Message, false);
            }
        }

        protected string ObtenerImagen(string nombreProducto)
        {
            return CatalogoImagenes.ObtenerRuta(nombreProducto);
        }

        private void MostrarMensaje(string mensaje, bool esExito)
        {
            pnlMensaje.Visible = true;
            lblMensaje.Text = mensaje;
            pnlMensaje.CssClass = esExito
                ? "alert alert-success d-flex align-items-center gap-2 mb-3"
                : "alert alert-warning d-flex align-items-center gap-2 mb-3";
        }
    }
}
