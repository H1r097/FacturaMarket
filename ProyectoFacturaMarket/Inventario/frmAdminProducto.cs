using Controlador;
using Controlador.Inventario;
using Entidades.ClasesPersonalizadas;
using ProyectoFacturaMarket.Estilos;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Inventario
{
    public partial class frmAdminProducto : Form
    {
        private readonly ProductoLN productoLN = new ProductoLN();

        public frmAdminProducto()
        {
            InitializeComponent();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            colPrecioCosto.DefaultCellStyle.Format = "N2";
            colPrecioVenta.DefaultCellStyle.Format = "N2";
            colStockActual.DefaultCellStyle.Format = "N0";
            colStockMinimo.DefaultCellStyle.Format = "N0";
        }

        private void frmAdminProducto_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
            ListarProductos();
        }

        private void ListarProductos(string filtro = "")
        {
            try
            {
                List<ProductoVista> lista = productoLN.ListarProductosVista(filtro);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = lista;
                dataGridView1.ClearSelection();
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar productos:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ListarProductos(textBox1.Text.Trim());
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            using (frmEditProducto frm = new frmEditProducto())
            {
                frm.label1.Text = "Insertar Producto";
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    ListarProductos(textBox1.Text.Trim());
                }
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto para modificar.", "Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProductoVista seleccionado = dataGridView1.CurrentRow.DataBoundItem as ProductoVista;
            if (seleccionado == null)
                return;

            using (frmEditProducto frm = new frmEditProducto())
            {
                frm.label1.Text = "Modificar Producto";
                frm.setDatos(seleccionado);
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    ListarProductos(textBox1.Text.Trim());
                }
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto para desactivar.", "Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProductoVista seleccionado = dataGridView1.CurrentRow.DataBoundItem as ProductoVista;
            if (seleccionado == null)
                return;

            DialogResult confirmacion = MessageBox.Show(
                "¿Desea desactivar el producto '" + seleccionado.NombreProducto + "'?",
                "Confirmar desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                if (productoLN.DesactivarProducto(seleccionado.IDProducto))
                {
                    MessageBox.Show("Producto desactivado correctamente.", "Productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ListarProductos(textBox1.Text.Trim());
                }
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desactivar producto:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

