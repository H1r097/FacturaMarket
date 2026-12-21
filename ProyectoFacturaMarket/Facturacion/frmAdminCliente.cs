using Controlador;
using Controlador.Facturacion;
using Entidades.Facturacion;
using ProyectoFacturaMarket.Estilos;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Facturacion
{
    public partial class frmAdminCliente : Form
    {
        private readonly ClienteLN clienteLN = new ClienteLN();

        public frmAdminCliente()
        {
            InitializeComponent();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void frmAdminCliente_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
            ListarClientes();
        }

        private void ListarClientes(string filtro = "")
        {
            try
            {
                List<Cliente> lista = clienteLN.ListarClientes(filtro);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = lista;
                dataGridView1.ClearSelection();
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar clientes:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ListarClientes(textBox1.Text.Trim());
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            AbrirDetalleClienteSeleccionado();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            ListarClientes(textBox1.Text.Trim());
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                AbrirDetalleClienteSeleccionado();
        }

        private void AbrirDetalleClienteSeleccionado()
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un cliente para consultar sus compras.", "Consulta de Clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cliente seleccionado = dataGridView1.CurrentRow.DataBoundItem as Cliente;
            if (seleccionado == null)
                return;

            using (frmDetalleCliente frm = new frmDetalleCliente(seleccionado))
            {
                frm.ShowDialog(this);
            }
        }
    }
}
