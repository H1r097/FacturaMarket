using ProyectoFacturaMarket_Web.Seguridad;
using System;
using System.Web.UI;

namespace ProyectoFacturaMarket_Web
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (SesionWeb.EstaAutenticado)
                Response.Redirect("~/Facturacion/Facturacion.aspx", false);
            else
                Response.Redirect("~/Seguridad/Login.aspx", false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
