using Controlador;
using Controlador.Seguridad;
using Entidades.Seguridad;
using System;
using System.Web.UI;

namespace ProyectoFacturaMarket_Web.Seguridad
{
    public partial class Login : Page
    {
        private readonly UsuarioLN usuarioLN = new UsuarioLN();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && SesionWeb.EstaAutenticado)
            {
                Response.Redirect("~/Facturacion/Facturacion.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            pnlError.Visible = false;

            try
            {
                Usuario usuario = usuarioLN.ValidarLogin(txtUsuario.Text, txtClave.Text);
                if (usuario == null)
                {
                    MostrarError("Las credenciales son incorrectas o el usuario se encuentra inactivo.");
                    txtClave.Text = string.Empty;
                    return;
                }

                SesionWeb.UsuarioActual = usuario;
                Response.Redirect("~/Facturacion/Facturacion.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarError(ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError("No fue posible iniciar sesión: " + ex.Message);
            }
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            pnlError.Visible = true;
        }
    }
}
