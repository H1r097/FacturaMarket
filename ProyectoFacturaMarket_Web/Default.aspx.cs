using Controlador;
using Controlador.Facturacion;
using Controlador.Inventario;
using Entidades.ClasesPersonalizadas;
using Entidades.Facturacion;
using Entidades.Inventario;
using ProyectoFacturaMarket_Web.Inventario;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFacturaMarket_Web
{
    public partial class Default : Page
    {
        private const string ClaveCarrito = "CarritoFactura";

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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string query = Request.QueryString["q"];
                if (!string.IsNullOrWhiteSpace(query))
                    txtFiltroNombre.Text = query.Trim();

                CargarCategorias();
                CargarCatalogo();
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

        private void CargarCatalogo()
        {
            try
            {
                int idCategoria = 0;
                int.TryParse(ddlCategoria.SelectedValue, out idCategoria);

                List<ProductoVista> productos = productoLN.ListarProductosVista(txtFiltroNombre.Text.Trim(), idCategoria);
                lblTotalCatalogo.Text = productos.Count.ToString();
                pnlVacio.Visible = productos.Count == 0;

                rptProductos.DataSource = productos;
                rptProductos.DataBind();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        protected void Filtros_Changed(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            CargarCatalogo();
        }

        protected void btnVerTodos_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            txtFiltroNombre.Text = string.Empty;
            if (ddlCategoria.Items.Count > 0)
                ddlCategoria.SelectedIndex = 0;
            CargarCatalogo();
        }

        protected void rptProductos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Agregar")
                return;

            pnlMensaje.Visible = false;

            TextBox txtCantidad = e.Item.FindControl("txtCantidad") as TextBox;
            int cantidad = 1;
            if (txtCantidad == null ||
                !int.TryParse(txtCantidad.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out cantidad) ||
                cantidad <= 0)
            {
                MostrarMensaje("Ingresa una cantidad entera válida mayor que cero.", false);
                return;
            }

            try
            {
                int idProducto = Convert.ToInt32(e.CommandArgument);
                Producto producto = productoLN.ObtenerPorId(idProducto);
                if (producto == null)
                {
                    MostrarMensaje("El producto seleccionado ya no está disponible.", false);
                    CargarCatalogo();
                    return;
                }

                List<DetalleFactura> carrito = Carrito;
                DetalleFactura existente = carrito.FirstOrDefault(d => d.IDProducto == producto.IDProducto);
                int cantidadActual = existente == null ? 0 : existente.Cantidad;

                if (!facturaLN.ValidarStockDisponible(producto, cantidadActual, cantidad, out int disponible))
                {
                    MostrarMensaje("Stock insuficiente para " + producto.NombreProducto + ". Disponible: " + disponible.ToString("N0", CultureInfo.CurrentCulture), false);
                    return;
                }

                if (existente == null)
                    carrito.Add(new DetalleFactura(producto, cantidad));
                else
                    existente.Cantidad = cantidadActual + cantidad;

                Carrito = carrito;

                SiteMaster master = Master as SiteMaster;
                master?.ActualizarContadorCarrito();

                MostrarMensaje("Se agregó \"" + producto.NombreProducto + "\" (" + cantidad.ToString("N0", CultureInfo.CurrentCulture) + ") a tu carrito.", true);
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        protected string ObtenerImagen(string imagenUrl, string nombreProducto, string nombreCategoria)
        {
            string ruta = CatalogoImagenes.ObtenerRutaConRespaldo(imagenUrl, nombreProducto, nombreCategoria);
            return ResolveUrl("~/" + ruta.TrimStart('~', '/'));
        }

        protected string ObtenerClaseBadgeStock(string estado)
        {
            if (estado == "AGOTADO") return "badge-stock-agotado";
            if (estado == "STOCK BAJO") return "badge-stock-bajo";
            return "badge-stock-normal";
        }

        protected string ObtenerTextoStock(string estado, int stock)
        {
            if (estado == "AGOTADO") return "Agotado";
            if (estado == "STOCK BAJO") return "Quedan " + stock.ToString("N0", CultureInfo.CurrentCulture);
            return "Stock: " + stock.ToString("N0", CultureInfo.CurrentCulture);
        }

        private void MostrarMensaje(string mensaje, bool esExito)
        {
            pnlMensaje.Visible = true;
            lblMensaje.Text = mensaje;
            pnlMensaje.CssClass = esExito
                ? "alert alert-success d-flex align-items-center justify-content-between gap-2 mb-4"
                : "alert alert-warning d-flex align-items-center justify-content-between gap-2 mb-4";
        }
    }
}
