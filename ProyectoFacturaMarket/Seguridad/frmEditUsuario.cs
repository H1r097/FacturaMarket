using Controlador;
using Controlador.Seguridad;
using Entidades.Seguridad;
using ProyectoFacturaMarket.Estilos;
using System;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Seguridad
{
    public partial class frmEditUsuario : Form
    {
        private readonly UsuarioLN usuarioLN = new UsuarioLN();
        private int idUsuario;
        private bool esModificacion;

        public frmEditUsuario()
        {
            InitializeComponent();
            Load += frmEditUsuario_Load;
            cmbRol.SelectedIndex = 1; // Cajero por defecto
            chkEstado.Checked = true;
        }

        private void frmEditUsuario_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
        }

        public void setDatos(Usuario usuario)
        {
            if (usuario == null)
                return;

            esModificacion = true;
            idUsuario = usuario.IDUsuario;
            txtNombreUsuario.Text = usuario.NombreUsuario;
            txtCedula.Text = usuario.Cedula;
            txtUsername.Text = usuario.Username;
            txtContrasena.Text = string.Empty;
            chkEstado.Checked = usuario.Estado;

            int idx = cmbRol.FindStringExact(usuario.Rol);
            if (idx >= 0)
                cmbRol.SelectedIndex = idx;
            else
                cmbRol.SelectedIndex = 0;
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
            {
                MessageBox.Show("Ingrese el nombre completo del usuario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreUsuario.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCedula.Text))
            {
                MessageBox.Show("Ingrese la cédula del usuario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Ingrese el nombre de usuario (username).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                string msg = esModificacion
                    ? "Ingrese la contraseña (actual o nueva) para guardar la modificación."
                    : "Ingrese la contraseña del usuario.";
                MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContrasena.Focus();
                return false;
            }

            if (cmbRol.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un rol.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRol.Focus();
                return false;
            }

            return true;
        }

        private Usuario CrearObjeto()
        {
            return new Usuario
            {
                IDUsuario = idUsuario,
                NombreUsuario = txtNombreUsuario.Text.Trim(),
                Cedula = txtCedula.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Contrasena = txtContrasena.Text.Trim(),
                Rol = cmbRol.SelectedItem.ToString(),
                Estado = chkEstado.Checked
            };
        }

        private void Guardar()
        {
            if (!ValidarDatos())
                return;

            try
            {
                Usuario usuario = CrearObjeto();
                if (!esModificacion)
                {
                    usuarioLN.RegistrarUsuario(usuario);
                    MessageBox.Show("Usuario registrado correctamente.", "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    usuarioLN.ModificarUsuario(usuario);
                    MessageBox.Show("Usuario modificado correctamente.", "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Validación de usuarios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar usuario:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

