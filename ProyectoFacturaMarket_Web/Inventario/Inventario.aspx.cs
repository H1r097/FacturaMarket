using Controlador;
using Controlador.Inventario;
using Entidades.ClasesPersonalizadas;
using Entidades.Inventario;
using ProyectoFacturaMarket_Web.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFacturaMarket_Web.Inventario
{
    public partial class Inventario : Page
    {
        private readonly CategoriaLN categoriaLN = new CategoriaLN();
        private readonly ProductoLN productoLN = new ProductoLN();

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!SesionWeb.EsAdmin)
            {
                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SesionWeb.EsAdmin)
                return;

            if (!IsPostBack)
            {
                CargarCategorias();
                CargarInventario();
            }
        }

        private void CargarCategorias()
        {
            try
            {
                List<Categoria> categorias = categoriaLN.ListarCategorias();
                categorias.Insert(0, new Categoria(0, "Todas las categorías", true));
                ddlFiltroCategoria.DataSource = categorias;
                ddlFiltroCategoria.DataTextField = "NombreCategoria";
                ddlFiltroCategoria.DataValueField = "IDCategoria";
                ddlFiltroCategoria.DataBind();
            }
            catch (ControladorExcepciones ex)
            {
                lblMensaje.Text = ex.Message;
                pnlMensaje.Visible = true;
            }
        }

        private void CargarInventario()
        {
            pnlMensaje.Visible = false;
            try
            {
                int idCategoria = 0;
                int.TryParse(ddlFiltroCategoria.SelectedValue, out idCategoria);

                List<ProductoVista> lista = productoLN.ListarProductosVista(txtBuscar.Text.Trim(), idCategoria);
                gvInventario.DataSource = lista;
                gvInventario.DataBind();

                lblTotalProductos.Text = lista.Count.ToString();
                lblStockNormal.Text = lista.Count(p => p.EstadoStock == "NORMAL").ToString();
                lblStockBajo.Text = lista.Count(p => p.EstadoStock == "STOCK BAJO").ToString();
                lblAgotados.Text = lista.Count(p => p.EstadoStock == "AGOTADO").ToString();
            }
            catch (ControladorExcepciones ex)
            {
                lblMensaje.Text = ex.Message;
                pnlMensaje.Visible = true;
            }
        }

        protected void Filtros_Changed(object sender, EventArgs e)
        {
            CargarInventario();
        }

        protected void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarCategorias();
            CargarInventario();
        }

        protected void gvInventario_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            ProductoVista item = e.Row.DataItem as ProductoVista;
            if (item == null)
                return;

            if (item.EstadoStock == "AGOTADO")
                e.Row.CssClass = "fm-row-agotado";
            else if (item.EstadoStock == "STOCK BAJO")
                e.Row.CssClass = "fm-row-bajo";
        }

        protected string ObtenerImagen(string imagenUrl, string nombreProducto, string nombreCategoria)
        {
            string ruta = CatalogoImagenes.ObtenerRutaConRespaldo(imagenUrl, nombreProducto, nombreCategoria);
            return ResolveUrl("~/" + ruta.TrimStart('~', '/'));
        }

        protected string ObtenerClaseBadge(string estado)
        {
            if (estado == "AGOTADO") return "badge-stock-agotado";
            if (estado == "STOCK BAJO") return "badge-stock-bajo";
            return "badge-stock-normal";
        }
    }
}

