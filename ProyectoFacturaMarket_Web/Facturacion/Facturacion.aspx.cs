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
            AplicarCandadoDescuento(false);

            if (!IsPostBack)
            {
                CargarClienteInicial();
                EnlazarCarritoYTotales(recalcularDescuentoAutomatico: true);

                if (SesionWeb.EsAdmin)
                    CargarFacturasRecientes();
            }
        }

        private void AplicarCandadoDescuento(bool aplicaAutomatico)
        {
            bool esAdmin = SesionWeb.EsAdmin;
            txtDescuento.Enabled = esAdmin;
            txtDescuento.ReadOnly = !esAdmin;
            btnAplicarDescuento.Enabled = esAdmin;
            btnAplicarDescuento.Visible = esAdmin;
            lblCandadoDescuento.Visible = !esAdmin;
            lblCandadoDescuento.Text = aplicaAutomatico ? "Automático por frecuencia" : "Solo Administrador";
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

        private void EnlazarCarritoYTotales(bool recalcularDescuentoAutomatico = true)
        {
            List<DetalleFactura> carrito = Carrito;
            gvCarrito.DataSource = carrito;
            gvCarrito.DataBind();
            lblCantidadLineas.Text = carrito.Count.ToString();

            ResultadoDescuentoFrecuencia frecuencia = facturaLN.CalcularDescuentoFrecuenciaMensual(ClienteActual, carrito);
            pnlDescuentoFrecuente.Visible = frecuencia.AplicaDescuento;
            lblDescuentoFrecuente.Text = frecuencia.Leyenda;
            AplicarCandadoDescuento(frecuencia.AplicaDescuento);

            decimal descuento = 0m;
            if (!SesionWeb.EsAdmin || recalcularDescuentoAutomatico)
            {
                descuento = frecuencia.MontoDescuento;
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

        protected void btnConsumidorFinal_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            CargarConsumidorFinal();
            EnlazarCarritoYTotales(recalcularDescuentoAutomatico: true);
        }

        protected void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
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
                EnlazarCarritoYTotales(recalcularDescuentoAutomatico: true);
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        protected void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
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
                EnlazarCarritoYTotales(recalcularDescuentoAutomatico: true);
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
            EnlazarCarritoYTotales();
        }

        protected void btnAplicarDescuento_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            if (!SesionWeb.EsAdmin)
            {
                MostrarMensaje("Solo un usuario Administrador puede modificar el descuento manualmente.", false);
                EnlazarCarritoYTotales(recalcularDescuentoAutomatico: true);
                return;
            }
            EnlazarCarritoYTotales(recalcularDescuentoAutomatico: false);
        }

        protected void btnNuevaFactura_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            pnlFacturaEmitida.Visible = false;
            Carrito = new List<DetalleFactura>();
            txtDescuento.Text = "0.00";
            CargarClienteInicial();
            EnlazarCarritoYTotales();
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

            decimal descuento;
            if (SesionWeb.EsAdmin)
            {
                if (!decimal.TryParse(txtDescuento.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out descuento))
                {
                    MostrarMensaje("Ingrese un descuento numérico válido.", false);
                    return;
                }
            }
            else
            {
                ResultadoDescuentoFrecuencia frecuencia = facturaLN.CalcularDescuentoFrecuenciaMensual(ClienteActual, Carrito);
                descuento = frecuencia.MontoDescuento;
                txtDescuento.Text = descuento.ToString("N2", CultureInfo.CurrentCulture);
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
                lblTotalEmitido.Text = factura.TotalPagar.ToString("N2", CultureInfo.CurrentCulture);
                hlDescargarPdf.NavigateUrl = "~/Facturacion/DescargarComprobante.aspx?id=" + factura.IDFactura;
                pnlFacturaEmitida.Visible = true;

                Carrito = new List<DetalleFactura>();
                txtDescuento.Text = "0.00";
                CargarClienteInicial();
                EnlazarCarritoYTotales();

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
