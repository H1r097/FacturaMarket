using Controlador;
using Controlador.Facturacion;
using Entidades.Facturacion;
using Entidades.Seguridad;
using ProyectoFacturaMarket_Web.Seguridad;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFacturaMarket_Web.Facturacion
{
    public partial class MisPedidos : Page
    {
        private readonly FacturaLN facturaLN = new FacturaLN();

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!SesionWeb.EstaAutenticado)
            {
                Response.Redirect("~/Seguridad/Login.aspx?returnUrl=~/Facturacion/MisPedidos.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SesionWeb.EstaAutenticado)
                return;

            if (!IsPostBack)
            {
                CargarPedidos();
            }
        }

        private void CargarPedidos()
        {
            pnlMensaje.Visible = false;
            Usuario usuario = SesionWeb.UsuarioActual;
            if (usuario == null)
                return;

            try
            {
                List<Factura> pedidos = facturaLN.ListarFacturasPorCliente(
                    usuario.IDUsuario,
                    usuario.Cedula,
                    txtBuscar.Text.Trim());

                gvPedidos.DataSource = pedidos;
                gvPedidos.DataBind();

                lblTotalPedidos.Text = pedidos.Count.ToString();
                decimal totalComprado = pedidos.Sum(f => f.TotalPagar);
                lblTotalComprado.Text = totalComprado.ToString("N2", CultureInfo.CurrentCulture);

                Factura ultima = pedidos.FirstOrDefault();
                lblUltimaCompra.Text = ultima == null
                    ? "Sin compras aún"
                    : ultima.FechaFactura.ToString("dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture);
            }
            catch (ControladorExcepciones ex)
            {
                lblMensaje.Text = ex.Message;
                pnlMensaje.Visible = true;
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            pnlDetallePedido.Visible = false;
            CargarPedidos();
        }

        protected void gvPedidos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "VerDetalle")
                return;

            Usuario usuario = SesionWeb.UsuarioActual;
            if (usuario == null)
                return;

            int idFactura = Convert.ToInt32(e.CommandArgument);

            try
            {
                // Verificar que la factura pertenezca al usuario autenticado
                List<Factura> pedidosCliente = facturaLN.ListarFacturasPorCliente(usuario.IDUsuario, usuario.Cedula);
                Factura seleccionada = pedidosCliente.FirstOrDefault(f => f.IDFactura == idFactura);
                if (seleccionada == null)
                {
                    lblMensaje.Text = "No tienes permiso para consultar el detalle de ese comprobante.";
                    pnlMensaje.Visible = true;
                    pnlDetallePedido.Visible = false;
                    return;
                }

                List<DetalleFactura> detalles = facturaLN.ListarDetallesPorFactura(idFactura);
                lblNumeroDetalle.Text = seleccionada.NumeroFactura;
                hlDescargarDetallePdf.NavigateUrl = "~/Facturacion/DescargarComprobante.aspx?id=" + idFactura;
                gvDetalles.DataSource = detalles;
                gvDetalles.DataBind();
                pnlDetallePedido.Visible = true;
            }
            catch (ControladorExcepciones ex)
            {
                lblMensaje.Text = ex.Message;
                pnlMensaje.Visible = true;
            }
        }
    }
}
