using Controlador;
using Controlador.Inventario;
using Entidades.Inventario;
using ProyectoFacturaMarket.Estilos;
using System;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Inventario
{
    public partial class frmEditCategoria : Form
    {
        private readonly CategoriaLN categoriaLN = new CategoriaLN();
        private int idCategoria;
        private bool esModificacion;

        public frmEditCategoria()
        {
            InitializeComponent();
            Load += frmEditCategoria_Load;
        }

        private void frmEditCategoria_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
        }

        public void setDatos(Categoria categoria)
        {
            if (categoria == null)
                return;

            esModificacion = true;
            idCategoria = categoria.IDCategoria;
            txtNombreCategoria.Text = categoria.NombreCategoria;
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombreCategoria.Text))
            {
                MessageBox.Show("Ingrese el nombre de la categoría.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCategoria.Focus();
                return false;
            }

            return true;
        }

        private Categoria CrearObjeto()
        {
            return new Categoria
            {
                IDCategoria = idCategoria,
                NombreCategoria = txtNombreCategoria.Text.Trim(),
                Estado = true
            };
        }

        private void Guardar()
        {
            if (!ValidarDatos())
                return;

            try
            {
                Categoria categoria = CrearObjeto();
                if (!esModificacion)
                {
                    categoriaLN.InsertarCategoria(categoria);
                    MessageBox.Show("Categoría registrada correctamente.", "Categorías", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    categoriaLN.ModificarCategoria(categoria);
                    MessageBox.Show("Categoría modificada correctamente.", "Categorías", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Validación de categorías", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCategoria.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar categoría:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

