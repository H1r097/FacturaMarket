using Controlador;
using Controlador.Seguridad;
using Entidades.Seguridad;
using ProyectoFacturaMarket.Facturacion;
using System;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Seguridad
{
    public partial class Form1 : Form
    {
        private readonly UsuarioLN usuarioLN = new UsuarioLN();

        public Form1()
        {
            InitializeComponent();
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

                SesionUsuario.IniciarSesion(usuario);
                Principal principal = new Principal();
                principal.FormClosed += Principal_FormClosed;
                principal.Show();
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

        private void Principal_FormClosed(object sender, FormClosedEventArgs e)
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
