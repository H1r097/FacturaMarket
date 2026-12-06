using Controlador.Facturacion;
using Entidades.Facturacion;
using ProyectoFacturaMarket_Web.Seguridad;
using System;
using System.Linq;
using System.Web.UI;

namespace ProyectoFacturaMarket_Web.Facturacion
{
    public partial class DescargarComprobante : Page
    {
        private const string ClaveUltimaFactura = "UltimaFacturaEmitida";
        private readonly FacturaLN facturaLN = new FacturaLN();

        protected void Page_Load(object sender, EventArgs e)
        {
            Factura factura = ObtenerFacturaSolicitada();
            if (factura == null)
            {
                Response.Redirect("~/Facturacion/Facturacion.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            byte[] pdfBytes = GeneradorComprobantePdf.Generar(factura);
            string nombreSeguro = (factura.NumeroFactura ?? "Comprobante").Replace("/", "-").Replace("\\", "-");

            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=Comprobante_" + nombreSeguro + ".pdf");
            Response.AddHeader("Content-Length", pdfBytes.Length.ToString());
            Response.BinaryWrite(pdfBytes);
            Response.Flush();
            Context.ApplicationInstance.CompleteRequest();
        }

        private Factura ObtenerFacturaSolicitada()
        {
            if (int.TryParse(Request.QueryString["id"], out int idFactura) && idFactura > 0)
            {
                if (!SesionWeb.EstaAutenticado)
                    return null;

                Factura encontrada = facturaLN.ListarFacturas().FirstOrDefault(f => f.IDFactura == idFactura);
                if (encontrada == null)
                    return null;

                bool perteneceAlCliente =
                    encontrada.IdUsuario == SesionWeb.UsuarioActual.IDUsuario ||
                    (!string.IsNullOrWhiteSpace(SesionWeb.UsuarioActual.Cedula) &&
                     encontrada.Cliente != null &&
                     !string.IsNullOrWhiteSpace(encontrada.Cliente.Identificacion) &&
                     string.Equals(encontrada.Cliente.Identificacion.Trim(), SesionWeb.UsuarioActual.Cedula.Trim(), StringComparison.OrdinalIgnoreCase));

                if (!SesionWeb.EsAdmin && !perteneceAlCliente)
                    return null;

                encontrada.Detalles = facturaLN.ListarDetallesPorFactura(idFactura);
                return encontrada;
            }

            return Session[ClaveUltimaFactura] as Factura;
        }
    }
}

