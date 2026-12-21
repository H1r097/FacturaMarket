using Controlador;
using Controlador.Inventario;
using Entidades.Inventario;
using ProyectoFacturaMarket.Estilos;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Inventario
{
    public partial class frmAdminCategoria : Form
    {
        private readonly CategoriaLN categoriaLN = new CategoriaLN();

        public frmAdminCategoria()
        {
            InitializeComponent();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void frmAdminCategoria_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
            ListarCategorias();
        }

        private void ListarCategorias(string filtro = "")
        {
            try
            {
                List<Categoria> lista = categoriaLN.ListarCategorias(filtro);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = lista;
                dataGridView1.ClearSelection();
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Categorías", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar categorías:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ListarCategorias(textBox1.Text.Trim());
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            using (frmEditCategoria frm = new frmEditCategoria())
            {
                frm.label1.Text = "Insertar Categoría";
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    ListarCategorias(textBox1.Text.Trim());
                }
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una categoría para modificar.", "Categorías", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Categoria seleccionada = dataGridView1.CurrentRow.DataBoundItem as Categoria;
            if (seleccionada == null)
                return;

            using (frmEditCategoria frm = new frmEditCategoria())
            {
                frm.label1.Text = "Modificar Categoría";
                frm.setDatos(seleccionada);
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    ListarCategorias(textBox1.Text.Trim());
                }
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una categoría para desactivar.", "Categorías", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Categoria seleccionada = dataGridView1.CurrentRow.DataBoundItem as Categoria;
            if (seleccionada == null)
                return;

            DialogResult confirmacion = MessageBox.Show(
                "¿Desea desactivar la categoría '" + seleccionada.NombreCategoria + "'?",
                "Confirmar desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                if (categoriaLN.DesactivarCategoria(seleccionada.IDCategoria))
                {
                    MessageBox.Show("Categoría desactivada correctamente.", "Categorías", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ListarCategorias(textBox1.Text.Trim());
                }
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Categorías", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desactivar categoría:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

