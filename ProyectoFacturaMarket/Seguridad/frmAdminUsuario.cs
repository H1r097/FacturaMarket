using Controlador;
using Controlador.Seguridad;
using Entidades.Seguridad;
using ProyectoFacturaMarket.Estilos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Seguridad
{
    public partial class frmAdminUsuario : Form
    {
        private readonly UsuarioLN usuarioLN = new UsuarioLN();

        public frmAdminUsuario()
        {
            InitializeComponent();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void frmAdminUsuario_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
            ListarUsuarios();
        }

        private void ListarUsuarios(string filtro = "")
        {
            try
            {
                // Mostrar unicamente personal de tienda (Administrador y Cajero), excluyendo rol Cliente
                List<Usuario> lista = usuarioLN.ListarUsuarios(filtro)
                    .Where(u =>
                        string.Equals(u.Rol, "Administrador", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(u.Rol, "Cajero", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = lista;
                dataGridView1.ClearSelection();
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar usuarios:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ListarUsuarios(textBox1.Text.Trim());
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            using (frmEditUsuario frm = new frmEditUsuario())
            {
                frm.label1.Text = "Insertar Usuario";
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    ListarUsuarios(textBox1.Text.Trim());
                }
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario para modificar.", "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Usuario seleccionado = dataGridView1.CurrentRow.DataBoundItem as Usuario;
            if (seleccionado == null)
                return;

            using (frmEditUsuario frm = new frmEditUsuario())
            {
                frm.label1.Text = "Modificar Usuario";
                frm.setDatos(seleccionado);
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    ListarUsuarios(textBox1.Text.Trim());
                }
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario para desactivar.", "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Usuario seleccionado = dataGridView1.CurrentRow.DataBoundItem as Usuario;
            if (seleccionado == null)
                return;

            if (seleccionado.IDUsuario == SesionUsuario.IDUsuario)
            {
                MessageBox.Show("No puede desactivar el usuario con el que inició sesión.", "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult res = MessageBox.Show(
                "¿Desea desactivar al usuario '" + seleccionado.NombreUsuario + "'?",
                "Confirmar desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res != DialogResult.Yes)
                return;

            try
            {
                if (usuarioLN.DesactivarUsuario(seleccionado.IDUsuario))
                {
                    MessageBox.Show("Usuario desactivado correctamente.", "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ListarUsuarios(textBox1.Text.Trim());
                }
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desactivar usuario:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

