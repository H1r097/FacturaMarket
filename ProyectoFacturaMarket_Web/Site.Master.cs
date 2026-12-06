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
        protected void Page_Load(object sender, EventArgs e)
        {
            Usuario usuario = SesionWeb.UsuarioActual;
            bool autenticado = usuario != null;
            bool esAdmin = SesionWeb.EsAdmin;
            bool esCliente = SesionWeb.EsCliente;

            phVisitante.Visible = !autenticado;
            phAutenticado.Visible = autenticado;

            if (autenticado)
            {
                lblUsuarioTop.Text = usuario.NombreUsuario + " (" + usuario.Rol + ")";
                lblMiCuenta.Text = usuario.NombreUsuario;
                lblRolCuenta.Text = "Rol: " + usuario.Rol;
            }
            else
            {
                lblUsuarioTop.Text = "Bienvenido a FacturaMarket";
                lblMiCuenta.Text = "Mi cuenta";
            }

            // Mis Pedidos visible para usuarios autenticados con rol Cliente
            liMisPedidos.Visible = esCliente;
            liMisPedidosMenu.Visible = esCliente;

            // Opciones administrativas visibles unicamente para Administrador
            liInventario.Visible = esAdmin;
            liProductos.Visible = esAdmin;
            liCategorias.Visible = esAdmin;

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
            if (ruta.IndexOf("Default.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
                hlCatalogo.CssClass += " active";
            else if (ruta.IndexOf("Facturacion.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
                hlFacturacion.CssClass += " active";
            else if (ruta.IndexOf("MisPedidos.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
                hlMisPedidos.CssClass += " active";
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
            Response.Redirect("~/Default.aspx?q=" + HttpUtility.UrlEncode(termino), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void lnkCerrarSesion_Click(object sender, EventArgs e)
        {
            SesionWeb.CerrarSesion();
            Response.Redirect("~/Default.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
