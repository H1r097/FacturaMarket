using Controlador;
using Controlador.Seguridad;
using Entidades.Seguridad;
using ProyectoFacturaMarket.Estilos;
using System;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Seguridad
{
    public partial class frmLogin : Form
    {
        private readonly UsuarioLN usuarioLN = new UsuarioLN();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
            txtUsuario.Focus();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario usuario = usuarioLN.ValidarLogin(txtUsuario.Text, txtClave.Text);
                if (usuario == null)
                {
                    MessageBox.Show("Las credenciales son incorrectas o el usuario está inactivo.",
                        "No se pudo iniciar sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClave.Clear();
                    txtClave.Focus();
                    return;
                }

                bool rolPermitido =
                    string.Equals(usuario.Rol, "Administrador", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(usuario.Rol, "Cajero", StringComparison.OrdinalIgnoreCase);

                if (!rolPermitido)
                {
                    SesionUsuario.CerrarSesion();
                    string mensaje = string.Equals(usuario.Rol, "Cliente", StringComparison.OrdinalIgnoreCase)
                        ? "El rol Cliente no tiene acceso a la aplicación de escritorio.\r\nPor favor, utilice la tienda Web de FacturaMarket."
                        : "El rol '" + usuario.Rol + "' no está autorizado para ingresar a la aplicación de escritorio.";

                    MessageBox.Show(mensaje, "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClave.Clear();
                    txtUsuario.Focus();
                    return;
                }

                SesionUsuario.IniciarSesion(usuario);
                frmMenuPrincipal menu = new frmMenuPrincipal();
                menu.FormClosed += MenuPrincipal_FormClosed;
                menu.Show();
                Hide();
            }
            catch (ControladorExcepciones ex)
            {
                SesionUsuario.CerrarSesion();
                Show();
                MessageBox.Show(ex.Message, "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                SesionUsuario.CerrarSesion();
                Show();
                MessageBox.Show("No fue posible iniciar sesión:\r\n\r\n" + ex.Message,
                    "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MenuPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (SesionUsuario.IDUsuario == 0)
            {
                txtClave.Clear();
                Show();
                Activate();
                txtUsuario.Focus();
                return;
            }

            Application.Exit();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

