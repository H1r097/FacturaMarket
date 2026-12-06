using Entidades.Facturacion;
using Entidades.Seguridad;
using ProyectoFacturaMarket_Web.Seguridad;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;

namespace ProyectoFacturaMarket_Web
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (!SesionWeb.EstaAutenticado)
            {
                Response.Redirect("~/Seguridad/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Usuario usuario = SesionWeb.UsuarioActual;
            if (usuario == null)
                return;

            lblUsuarioTop.Text = $"{usuario.NombreUsuario} ({usuario.Rol})";
            liCategorias.Visible = SesionWeb.EsAdmin;

            ActualizarContadorCarrito();
            MarcarNavegacionActiva();
        }

        public void ActualizarContadorCarrito()
        {
            List<DetalleFactura> carrito = Session["CarritoFactura"] as List<DetalleFactura>;
            lblItemsCarrito.Text = carrito == null ? "0" : carrito.Count.ToString();
        }

        private void MarcarNavegacionActiva()
        {
            string ruta = Request.AppRelativeCurrentExecutionFilePath ?? string.Empty;
            if (ruta.IndexOf("Facturacion.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
                hlFacturacion.CssClass += " active";
            else if (ruta.IndexOf("Inventario.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
                hlInventario.CssClass += " active";
            else if (ruta.IndexOf("Productos.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
                hlProductos.CssClass += " active";
            else if (ruta.IndexOf("Categorias.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
                hlCategorias.CssClass += " active";
        }

        protected void btnBuscarGlobal_Click(object sender, EventArgs e)
        {
            string termino = (txtBusquedaRapida.Text ?? string.Empty).Trim();
            Response.Redirect("~/Facturacion/Facturacion.aspx?q=" + HttpUtility.UrlEncode(termino), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void lnkCerrarSesion_Click(object sender, EventArgs e)
        {
            SesionWeb.CerrarSesion();
            Response.Redirect("~/Seguridad/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
