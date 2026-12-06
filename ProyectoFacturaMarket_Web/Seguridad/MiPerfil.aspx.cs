using Controlador;
using Controlador.Facturacion;
using Controlador.Seguridad;
using Entidades.Facturacion;
using Entidades.Seguridad;
using System;
using System.Web.UI;

namespace ProyectoFacturaMarket_Web.Seguridad
{
    public partial class MiPerfil : Page
    {
        private readonly UsuarioLN usuarioLN = new UsuarioLN();
        private readonly ClienteLN clienteLN = new ClienteLN();

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!SesionWeb.EstaAutenticado)
            {
                Response.Redirect("~/Seguridad/Login.aspx?returnUrl=~/Seguridad/MiPerfil.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SesionWeb.EstaAutenticado)
                return;

            hlMisPedidos.Visible = SesionWeb.EsCliente;

            if (!IsPostBack)
            {
                CargarDatosPerfil();
            }
        }

        private void CargarDatosPerfil()
        {
            Usuario usuario = SesionWeb.UsuarioActual;
            if (usuario == null)
                return;

            txtIdentificacion.Text = usuario.Cedula;
            txtUsername.Text = usuario.Username;

            Cliente cliente = null;
            if (!string.IsNullOrWhiteSpace(usuario.Cedula))
            {
                try
                {
                    cliente = clienteLN.BuscarPorIdentificacion(usuario.Cedula);
                }
                catch (ControladorExcepciones)
                {
                    cliente = null;
                }
            }

            if (cliente != null)
            {
                txtIdentificacion.Text = cliente.Identificacion;
                if (ddlTipoIdentificacion.Items.FindByValue(cliente.TipoIdentificacion) != null)
                    ddlTipoIdentificacion.SelectedValue = cliente.TipoIdentificacion;
                txtNombres.Text = cliente.NombreCliente;
                txtApellidos.Text = cliente.ApellidoCliente;
                txtTelefono.Text = cliente.Telefono;
                txtDireccion.Text = cliente.Direccion;
            }
            else
            {
                SepararNombreCompleto(usuario.NombreUsuario, out string nombres, out string apellidos);
                txtNombres.Text = nombres;
                txtApellidos.Text = apellidos;
                txtTelefono.Text = string.Empty;
                txtDireccion.Text = string.Empty;
            }
        }

        protected void btnGuardarDatos_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            Usuario usuarioActual = SesionWeb.UsuarioActual;
            if (usuarioActual == null)
                return;

            string cedulaAnterior = usuarioActual.Cedula;
            string identificacion = txtIdentificacion.Text.Trim();
            string tipoIdentificacion = ddlTipoIdentificacion.SelectedValue;
            string nombres = txtNombres.Text.Trim();
            string apellidos = txtApellidos.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string direccion = txtDireccion.Text.Trim();
            string username = txtUsername.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(apellidos))
            {
                MostrarMensaje("Ingresa tus nombres y apellidos.", false);
                return;
            }

            try
            {
                // 1. Actualizar cuenta de usuario en dbo.Usuario (SP_ModificarUsuario)
                Usuario usuarioEditado = new Usuario
                {
                    IDUsuario = usuarioActual.IDUsuario,
                    NombreUsuario = (nombres + " " + apellidos).Trim(),
                    Cedula = identificacion,
                    Username = username,
                    Contrasena = usuarioActual.Contrasena,
                    Rol = usuarioActual.Rol,
                    Estado = usuarioActual.Estado
                };

                usuarioLN.ModificarUsuario(usuarioEditado);

                // 2. Actualizar o crear ficha de facturacion en dbo.Cliente (SP_ModificarCliente / SP_InsertarCliente)
                Cliente clienteExistente = null;
                if (!string.IsNullOrWhiteSpace(cedulaAnterior))
                    clienteExistente = clienteLN.BuscarPorIdentificacion(cedulaAnterior);
                if (clienteExistente == null && !string.IsNullOrWhiteSpace(identificacion))
                    clienteExistente = clienteLN.BuscarPorIdentificacion(identificacion);

                Cliente clienteActualizado = new Cliente
                {
                    IDCliente = clienteExistente == null ? 0 : clienteExistente.IDCliente,
                    Identificacion = identificacion,
                    TipoIdentificacion = tipoIdentificacion,
                    NombreCliente = nombres,
                    ApellidoCliente = apellidos,
                    Direccion = direccion,
                    Telefono = telefono
                };

                if (clienteActualizado.IDCliente > 0)
                    clienteLN.ModificarCliente(clienteActualizado);
                else
                    clienteActualizado.IDCliente = clienteLN.RegistrarCliente(clienteActualizado);

                // 3. Refrescar sesion HTTP y datos precargados del carrito
                SesionWeb.UsuarioActual = usuarioEditado;
                Session["ClienteFactura"] = clienteActualizado;

                MostrarMensaje("Tus datos personales y de facturación se actualizaron correctamente.", true);
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
            catch (Exception ex)
            {
                MostrarMensaje("No fue posible guardar tus datos: " + ex.Message, false);
            }
        }

        protected void btnCambiarClave_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            Usuario usuarioActual = SesionWeb.UsuarioActual;
            if (usuarioActual == null)
                return;

            string claveActual = txtClaveActual.Text;
            string claveNueva = txtClaveNueva.Text;
            string claveConfirmar = txtClaveConfirmar.Text;

            if (string.IsNullOrWhiteSpace(claveActual))
            {
                MostrarMensaje("Ingresa tu contraseña actual.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(claveNueva) || claveNueva.Length < 4)
            {
                MostrarMensaje("La nueva contraseña debe tener al menos 4 caracteres.", false);
                return;
            }

            if (!string.Equals(claveNueva, claveConfirmar, StringComparison.Ordinal))
            {
                MostrarMensaje("La nueva contraseña y su confirmación no coinciden.", false);
                return;
            }

            try
            {
                Usuario verificado = usuarioLN.ValidarLogin(usuarioActual.Username, claveActual);
                if (verificado == null)
                {
                    MostrarMensaje("La contraseña actual es incorrecta.", false);
                    return;
                }

                Usuario usuarioEditado = new Usuario
                {
                    IDUsuario = usuarioActual.IDUsuario,
                    NombreUsuario = usuarioActual.NombreUsuario,
                    Cedula = usuarioActual.Cedula,
                    Username = usuarioActual.Username,
                    Contrasena = claveNueva,
                    Rol = usuarioActual.Rol,
                    Estado = usuarioActual.Estado
                };

                usuarioLN.ModificarUsuario(usuarioEditado);
                SesionWeb.UsuarioActual = usuarioEditado;

                txtClaveActual.Text = string.Empty;
                txtClaveNueva.Text = string.Empty;
                txtClaveConfirmar.Text = string.Empty;

                MostrarMensaje("Tu contraseña se actualizó correctamente.", true);
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
            catch (Exception ex)
            {
                MostrarMensaje("No fue posible actualizar la contraseña: " + ex.Message, false);
            }
        }

        private static void SepararNombreCompleto(string nombreCompleto, out string nombres, out string apellidos)
        {
            string texto = (nombreCompleto ?? string.Empty).Trim();
            int espacio = texto.IndexOf(' ');
            if (espacio <= 0)
            {
                nombres = texto;
                apellidos = string.Empty;
                return;
            }

            nombres = texto.Substring(0, espacio).Trim();
            apellidos = texto.Substring(espacio + 1).Trim();
        }

        private void MostrarMensaje(string mensaje, bool esExito)
        {
            pnlMensaje.Visible = true;
            lblMensaje.Text = mensaje;
            pnlMensaje.CssClass = esExito ? "alert alert-success mb-4" : "alert alert-warning mb-4";
        }
    }
}

