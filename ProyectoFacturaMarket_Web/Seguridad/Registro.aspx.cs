using Controlador;
using Controlador.Facturacion;
using Controlador.Seguridad;
using Entidades.Facturacion;
using Entidades.Seguridad;
using System;
using System.Web.UI;

namespace ProyectoFacturaMarket_Web.Seguridad
{
    public partial class Registro : Page
    {
        private readonly UsuarioLN usuarioLN = new UsuarioLN();
        private readonly ClienteLN clienteLN = new ClienteLN();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && SesionWeb.EstaAutenticado)
            {
                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;

            string nombres = txtNombres.Text.Trim();
            string apellidos = txtApellidos.Text.Trim();
            string cedula = txtCedula.Text.Trim();
            string username = txtUsername.Text.Trim();
            string contrasena = txtContrasena.Text;
            string confirmar = txtConfirmar.Text;

            if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(apellidos))
            {
                MostrarError("Ingresa tus nombres y apellidos.");
                return;
            }

            if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 4)
            {
                MostrarError("La contraseña debe tener al menos 4 caracteres.");
                return;
            }

            if (!string.Equals(contrasena, confirmar, StringComparison.Ordinal))
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            try
            {
                Usuario nuevoUsuario = new Usuario
                {
                    NombreUsuario = (nombres + " " + apellidos).Trim(),
                    Cedula = cedula,
                    Username = username,
                    Contrasena = contrasena,
                    Rol = "Cliente",
                    Estado = true
                };

                int idUsuario = usuarioLN.RegistrarUsuario(nuevoUsuario);
                nuevoUsuario.IDUsuario = idUsuario;

                // Vincular tambien su ficha de Cliente si no existe aun por identificacion
                if (clienteLN.BuscarPorIdentificacion(cedula) == null)
                {
                    clienteLN.RegistrarCliente(new Cliente
                    {
                        Identificacion = cedula,
                        TipoIdentificacion = cedula.Length == 13 ? "RUC" : "Cédula",
                        NombreCliente = nombres,
                        ApellidoCliente = apellidos,
                        Direccion = txtDireccion.Text.Trim(),
                        Telefono = txtTelefono.Text.Trim()
                    });
                }

                SesionWeb.UsuarioActual = nuevoUsuario;

                string returnUrl = Request.QueryString["returnUrl"];
                if (!string.IsNullOrWhiteSpace(returnUrl) && returnUrl.StartsWith("~/"))
                    Response.Redirect(returnUrl, false);
                else
                    Response.Redirect("~/Default.aspx", false);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarError(ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError("No fue posible crear tu cuenta: " + ex.Message);
            }
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.Text = mensaje;
            pnlMensaje.Visible = true;
        }
    }
}

