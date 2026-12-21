using Controlador;
using Controlador.Facturacion;
using Entidades.Facturacion;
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
        }

        private void frmAdminCliente_Load(object sender, EventArgs e)
        {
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
            ListarClientes(textBox1.Text.Trim());
        }
    }
}

