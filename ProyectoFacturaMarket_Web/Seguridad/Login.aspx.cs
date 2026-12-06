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
                RedirigirDespuesDeLogin();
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
                RedirigirDespuesDeLogin();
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

        private void RedirigirDespuesDeLogin()
        {
            string returnUrl = Request.QueryString["returnUrl"];
            if (!string.IsNullOrWhiteSpace(returnUrl) && returnUrl.StartsWith("~/"))
            {
                Response.Redirect(returnUrl, false);
            }
            else
            {
                Response.Redirect("~/Default.aspx", false);
            }
            Context.ApplicationInstance.CompleteRequest();
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            pnlError.Visible = true;
        }
    }
}
