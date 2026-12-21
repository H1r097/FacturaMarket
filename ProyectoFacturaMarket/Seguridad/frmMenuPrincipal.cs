using ProyectoFacturaMarket.Estilos;
using ProyectoFacturaMarket.Facturacion;
using ProyectoFacturaMarket.Inventario;
using ProyectoFacturaMarket.Reportes;
using System;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Seguridad
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void frmMenuPrincipal_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
            ConfigurarBarraEstado();
            ConfigurarPermisosPorRol();
        }

        private void frmMenuPrincipal_Shown(object sender, EventArgs e)
        {
            AbrirFormulario<frmFacturacion>();
        }

        private void ConfigurarBarraEstado()
        {
            Text = "FacturaMarket — Sistema de Gestión y Facturación (" + SesionUsuario.Rol + ")";
            toolStripStatusLabel1.Text = "Fecha: " + DateTime.Now.ToString("dd/MM/yyyy");
            toolStripStatusLabel2.Text = "   |   Usuario: " + SesionUsuario.NombreUsuario + " (" + SesionUsuario.Rol + ")";
        }

        private void ConfigurarPermisosPorRol()
        {
            bool esAdmin = SesionUsuario.EsAdmin;

            // Seguridad: Usuarios solo Administrador; Cerrar Sesión disponible para todos los roles autorizados
            usuariosToolStripMenuItem.Visible = esAdmin;
            usuariosToolStripMenuItem.Enabled = esAdmin;

            // Inventario: solo Administrador
            inventarioToolStripMenuItem.Visible = esAdmin;
            inventarioToolStripMenuItem.Enabled = esAdmin;

            // Reportes: solo Administrador
            reportesToolStripMenuItem.Visible = esAdmin;
            reportesToolStripMenuItem.Enabled = esAdmin;

            // Facturación: Administrador y Cajero
            facturacionToolStripMenuItem.Visible = true;
            facturacionToolStripMenuItem.Enabled = true;
        }

        private void AbrirFormulario<T>() where T : Form, new()
        {
            string nombre = typeof(T).Name;
            Form existente = Application.OpenForms[nombre];
            if (existente == null)
            {
                T f = new T
                {
                    MdiParent = this,
                    WindowState = FormWindowState.Maximized
                };
                f.Show();
            }
            else
            {
                existente.WindowState = FormWindowState.Maximized;
                existente.BringToFront();
            }
        }

        private bool VerificarPermisoAdmin()
        {
            if (SesionUsuario.EsAdmin)
                return true;

            MessageBox.Show("No tiene permisos de Administrador para acceder a este módulo.",
                "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        // Seguridad
        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!VerificarPermisoAdmin()) return;
            AbrirFormulario<frmAdminUsuario>();
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show(
                "¿Desea cerrar la sesión actual?",
                "Cerrar Sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            SesionUsuario.CerrarSesion();
            Close();
        }

        // Inventario (solo Administrador)
        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!VerificarPermisoAdmin()) return;
            AbrirFormulario<frmAdminCategoria>();
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!VerificarPermisoAdmin()) return;
            AbrirFormulario<frmAdminProducto>();
        }

        private void consultaInventarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!VerificarPermisoAdmin()) return;
            AbrirFormulario<frmInventario>();
        }

        // Facturación (Administrador y Cajero)
        private void nuevaVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario<frmFacturacion>();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario<frmAdminCliente>();
        }

        private void historialFacturasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario<frmHistorialFacturas>();
        }

        // Reportes (solo Administrador)
        private void reporteVentasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!VerificarPermisoAdmin()) return;
            AbrirFormulario<frmReporteVentas>();
        }

        private void reporteClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!VerificarPermisoAdmin()) return;
            AbrirFormulario<frmReporteClientes>();
        }

        private void reporteProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!VerificarPermisoAdmin()) return;
            AbrirFormulario<frmReporteProductos>();
        }
    }
}

