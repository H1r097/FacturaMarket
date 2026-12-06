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

        private readonly ClienteLN clienteLN = new ClienteLN();
        private readonly CategoriaLN categoriaLN = new CategoriaLN();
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

            if (!IsPostBack)
            {
                string busquedaInicial = Request.QueryString["q"];
                if (!string.IsNullOrWhiteSpace(busquedaInicial))
                    txtBuscarProducto.Text = busquedaInicial.Trim();

                CargarCategorias();
                CargarClienteInicial();
                CargarCatalogo();
                EnlazarCarritoYTotales();

                if (SesionWeb.EsAdmin)
                    CargarFacturasRecientes();
            }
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

                CargarConsumidorFinal();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        private void CargarCategorias()
        {
            try
            {
                List<Categoria> categorias = categoriaLN.ListarCategorias();
                categorias.Insert(0, new Categoria(0, "Todas las categorías", true));
                ddlCategoria.DataSource = categorias;
                ddlCategoria.DataTextField = "NombreCategoria";
                ddlCategoria.DataValueField = "IDCategoria";
                ddlCategoria.DataBind();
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

        private void CargarCatalogo()
        {
            try
            {
                int idCategoria = 0;
                int.TryParse(ddlCategoria.SelectedValue, out idCategoria);
                gvCatalogo.DataSource = productoLN.ListarProductosVista(txtBuscarProducto.Text.Trim(), idCategoria);
                gvCatalogo.DataBind();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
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

        private void EnlazarCarritoYTotales()
        {
            gvCarrito.DataSource = Carrito;
            gvCarrito.DataBind();

            decimal descuento = 0m;
            decimal.TryParse(txtDescuento.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out descuento);

            try
            {
                Factura totales = facturaLN.CalcularTotales(Carrito, descuento);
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
                    TipoIdentificacion = id.Length == 13 ? "RUC" : "Identificación",
                    NombreCliente = txtNombreCliente.Text,
                    ApellidoCliente = txtApellidoCliente.Text,
                    Direccion = string.Empty,
                    Telefono = string.Empty
                };

                nuevo.IDCliente = clienteLN.RegistrarCliente(nuevo);
                MostrarCliente(nuevo);
                btnRegistrarCliente.Visible = false;
                MostrarMensaje("Cliente registrado y asignado a la factura.", true);
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        protected void FiltrosCatalogo_Changed(object sender, EventArgs e)
        {
            CargarCatalogo();
        }

        protected void gvCatalogo_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "AgregarCarrito")
                return;

            pnlMensaje.Visible = false;

            if (!decimal.TryParse(txtCantidadAgregar.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal cantidad) || cantidad <= 0)
            {
                MostrarMensaje("Ingrese una cantidad válida mayor que cero.", false);
                return;
            }

            try
            {
                int idProducto = Convert.ToInt32(e.CommandArgument);
                Producto producto = productoLN.ObtenerPorId(idProducto);
                if (producto == null)
                {
                    MostrarMensaje("El producto ya no está disponible.", false);
                    CargarCatalogo();
                    return;
                }

                List<DetalleFactura> carrito = Carrito;
                DetalleFactura existente = carrito.FirstOrDefault(d => d.IDProducto == producto.IDProducto);
                decimal cantidadActual = existente == null ? 0m : existente.Cantidad;

                if (!facturaLN.ValidarStockDisponible(producto, cantidadActual, cantidad, out decimal disponible))
                {
                    MostrarMensaje("Stock insuficiente. Máximo disponible para agregar: " + disponible.ToString("N2", CultureInfo.CurrentCulture), false);
                    return;
                }

                if (existente == null)
                    carrito.Add(new DetalleFactura(producto, cantidad));
                else
                    existente.Cantidad = cantidadActual + cantidad;

                Carrito = carrito;
                EnlazarCarritoYTotales();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        protected void gvCarrito_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "QuitarItem")
                return;

            int idProducto = Convert.ToInt32(e.CommandArgument);
            List<DetalleFactura> carrito = Carrito;
            carrito.RemoveAll(d => d.IDProducto == idProducto);
            Carrito = carrito;
            EnlazarCarritoYTotales();
        }

        protected void btnAplicarDescuento_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            EnlazarCarritoYTotales();
        }

        protected void btnNuevaFactura_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            Carrito = new List<DetalleFactura>();
            txtDescuento.Text = "0.00";
            txtCantidadAgregar.Text = "1";
            CargarClienteInicial();
            CargarCatalogo();
            EnlazarCarritoYTotales();
        }

        protected void btnGuardarFactura_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;

            if (!SesionWeb.EstaAutenticado)
            {
                MostrarMensaje("Inicia sesión o crea tu cuenta de cliente antes de emitir la factura.", false);
                return;
            }

            if (!decimal.TryParse(txtDescuento.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal descuento))
            {
                MostrarMensaje("Ingrese un descuento numérico válido.", false);
                return;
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
                MostrarMensaje("Compra confirmada. Factura " + factura.NumeroFactura + " emitida por $" + factura.TotalPagar.ToString("N2", CultureInfo.CurrentCulture) + ".", true);

                Carrito = new List<DetalleFactura>();
                txtDescuento.Text = "0.00";
                CargarClienteInicial();
                CargarCatalogo();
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

        protected string ObtenerImagen(string nombreProducto, string nombreCategoria)
        {
            return CatalogoImagenes.ObtenerRuta(nombreProducto, nombreCategoria);
        }

        protected string ObtenerClaseBadgeStock(string estado)
        {
            if (estado == "AGOTADO") return "badge-stock-agotado";
            if (estado == "STOCK BAJO") return "badge-stock-bajo";
            return "badge-stock-normal";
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
