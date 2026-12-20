using Controlador;
using Controlador.Inventario;
using Entidades.ClasesPersonalizadas;
using Entidades.Inventario;
using ProyectoFacturaMarket.Seguridad;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Inventario
{
    public partial class FrmProductos : Form
    {
        private readonly CategoriaLN categoriaLN = new CategoriaLN();
        private readonly ProductoLN productoLN = new ProductoLN();
        private int idProductoSeleccionado;

        public FrmProductos()
        {
            InitializeComponent();
            Load += FrmProductos_Load;
            dgvProductos.SelectionChanged += DgvProductos_SelectionChanged;
            btnGuardar.Click += BtnGuardar_Click;
            btnModificar.Click += BtnModificar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;

            bool puedeAdministrar = SesionUsuario.EsAdmin;
            btnGuardar.Enabled = puedeAdministrar;
            btnModificar.Enabled = puedeAdministrar;
            btnEliminar.Enabled = puedeAdministrar;

            colStockActual.DefaultCellStyle.Format = "N0";
            colStockMinimo.DefaultCellStyle.Format = "N0";
        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                List<Categoria> categorias = categoriaLN.ListarCategorias();
                cmbCategoria.DataSource = null;
                cmbCategoria.DisplayMember = "NombreCategoria";
                cmbCategoria.ValueMember = "IDCategoria";
                cmbCategoria.DataSource = categorias;

                dgvProductos.DataSource = null;
                dgvProductos.DataSource = productoLN.ListarProductosVista();
                dgvProductos.ClearSelection();
                LimpiarCampos();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarError("cargar productos y categorías", ex);
            }
            catch (Exception ex)
            {
                MostrarError("cargar productos y categorías", ex);
            }
        }

        private void DgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
                return;

            ProductoVista fila = dgvProductos.SelectedRows[0].DataBoundItem as ProductoVista;
            if (fila == null)
                return;

            idProductoSeleccionado = fila.IDProducto;
            txtNombreProducto.Text = fila.NombreProducto;
            txtPrecioCosto.Text = fila.PrecioCosto.ToString(CultureInfo.CurrentCulture);
            txtPrecioVenta.Text = fila.PrecioVenta.ToString(CultureInfo.CurrentCulture);
            txtStockActual.Text = fila.StockActual.ToString("0", CultureInfo.CurrentCulture);
            txtStockMinimo.Text = fila.StockMinimo.ToString("0", CultureInfo.CurrentCulture);
            chkAplicaIva.Checked = fila.AplicaIva;
            cmbCategoria.SelectedValue = fila.IDCategoria;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!IntentarLeerProducto(out Producto producto))
                return;

            try
            {
                if (productoLN.InsertarProducto(producto) > 0)
                {
                    MessageBox.Show("El producto se guardó correctamente.", "Productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                }
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Validación de productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("guardar el producto", ex);
            }
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (!IntentarLeerProducto(out Producto producto))
                return;

            producto.IDProducto = idProductoSeleccionado;

            try
            {
                if (productoLN.ModificarProducto(producto))
                {
                    MessageBox.Show("El producto se modificó correctamente.", "Productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                }
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Validación de productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("modificar el producto", ex);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un producto para eliminar.", "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Desea desactivar el producto seleccionado?",
                "Confirmar desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                if (productoLN.DesactivarProducto(idProductoSeleccionado))
                {
                    MessageBox.Show("El producto se desactivó correctamente.", "Productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                }
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Error en productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("desactivar el producto", ex);
            }
        }

        private bool IntentarLeerProducto(out Producto producto)
        {
            producto = null;

            if (cmbCategoria.SelectedValue == null || !(cmbCategoria.SelectedValue is int))
            {
                MessageBox.Show("Seleccione una categoría activa.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategoria.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrecioCosto.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal precioCosto))
            {
                MessageBox.Show("El precio de costo debe ser un número válido.", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecioCosto.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrecioVenta.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal precioVenta))
            {
                MessageBox.Show("El precio de venta debe ser un número válido.", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecioVenta.Focus();
                return false;
            }

            if (!int.TryParse(txtStockActual.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int stockActual))
            {
                MessageBox.Show("El stock actual debe ser un número entero válido.", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStockActual.Focus();
                return false;
            }

            if (!int.TryParse(txtStockMinimo.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int stockMinimo))
            {
                MessageBox.Show("El stock mínimo debe ser un número entero válido.", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStockMinimo.Focus();
                return false;
            }

            producto = new Producto
            {
                NombreProducto = txtNombreProducto.Text,
                IDCategoria = (int)cmbCategoria.SelectedValue,
                PrecioCosto = precioCosto,
                PrecioVenta = precioVenta,
                StockActual = stockActual,
                StockMinimo = stockMinimo,
                AplicaIva = chkAplicaIva.Checked,
                Estado = true
            };
            return true;
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            dgvProductos.ClearSelection();
        }

        private void LimpiarCampos()
        {
            idProductoSeleccionado = 0;
            txtNombreProducto.Clear();
            txtPrecioCosto.Clear();
            txtPrecioVenta.Clear();
            txtStockActual.Clear();
            txtStockMinimo.Clear();
            chkAplicaIva.Checked = false;
            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;
        }

        private static void MostrarError(string operacion, Exception ex)
        {
            MessageBox.Show("No fue posible " + operacion + ":\r\n" + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
