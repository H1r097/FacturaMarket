using Controlador;
using Controlador.Inventario;
using Entidades.ClasesPersonalizadas;
using Entidades.Inventario;
using ProyectoFacturaMarket.Estilos;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Inventario
{
    public partial class frmEditProducto : Form
    {
        private readonly CategoriaLN categoriaLN = new CategoriaLN();
        private readonly ProductoLN productoLN = new ProductoLN();
        private int idProducto;
        private int idCategoriaPendiente;
        private string imagenUrlActual;
        private bool esModificacion;

        public frmEditProducto()
        {
            InitializeComponent();
            Load += frmEditProducto_Load;
            CargarCategorias();
        }

        private void frmEditProducto_Load(object sender, EventArgs e)
        {
            TemaFacturaMarket.Aplicar(this);
        }

        private void CargarCategorias()
        {
            try
            {
                List<Categoria> categorias = categoriaLN.ListarCategorias();
                cmbCategoria.DataSource = null;
                cmbCategoria.DisplayMember = "NombreCategoria";
                cmbCategoria.ValueMember = "IDCategoria";
                cmbCategoria.DataSource = categorias;

                if (idCategoriaPendiente > 0)
                    cmbCategoria.SelectedValue = idCategoriaPendiente;
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Categorías", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void setDatos(ProductoVista producto)
        {
            if (producto == null)
                return;

            esModificacion = true;
            idProducto = producto.IDProducto;
            idCategoriaPendiente = producto.IDCategoria;
            imagenUrlActual = producto.ImagenUrl;
            txtNombreProducto.Text = producto.NombreProducto;
            txtPrecioCosto.Text = producto.PrecioCosto.ToString("N2", CultureInfo.CurrentCulture);
            txtPrecioVenta.Text = producto.PrecioVenta.ToString("N2", CultureInfo.CurrentCulture);
            txtStockActual.Text = producto.StockActual.ToString("0", CultureInfo.CurrentCulture);
            txtStockMinimo.Text = producto.StockMinimo.ToString("0", CultureInfo.CurrentCulture);
            chkAplicaIva.Checked = producto.AplicaIva;

            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedValue = producto.IDCategoria;
        }

        private bool ValidarDatos(out decimal precioCosto, out decimal precioVenta, out int stockActual, out int stockMinimo)
        {
            precioCosto = 0m;
            precioVenta = 0m;
            stockActual = 0;
            stockMinimo = 0;

            if (string.IsNullOrWhiteSpace(txtNombreProducto.Text))
            {
                MessageBox.Show("Ingrese el nombre del producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreProducto.Focus();
                return false;
            }

            if (cmbCategoria.SelectedValue == null || !(cmbCategoria.SelectedValue is int))
            {
                MessageBox.Show("Seleccione una categoría activa.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategoria.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrecioCosto.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out precioCosto))
            {
                MessageBox.Show("El precio de costo debe ser un número válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecioCosto.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrecioVenta.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out precioVenta))
            {
                MessageBox.Show("El precio de venta debe ser un número válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecioVenta.Focus();
                return false;
            }

            if (!int.TryParse(txtStockActual.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out stockActual))
            {
                MessageBox.Show("El stock actual debe ser un número entero válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStockActual.Focus();
                return false;
            }

            if (!int.TryParse(txtStockMinimo.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out stockMinimo))
            {
                MessageBox.Show("El stock mínimo debe ser un número entero válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStockMinimo.Focus();
                return false;
            }

            return true;
        }

        private Producto CrearObjeto(decimal precioCosto, decimal precioVenta, int stockActual, int stockMinimo)
        {
            return new Producto
            {
                IDProducto = idProducto,
                NombreProducto = txtNombreProducto.Text.Trim(),
                IDCategoria = (int)cmbCategoria.SelectedValue,
                PrecioCosto = precioCosto,
                PrecioVenta = precioVenta,
                StockActual = stockActual,
                StockMinimo = stockMinimo,
                AplicaIva = chkAplicaIva.Checked,
                Estado = true,
                ImagenUrl = imagenUrlActual
            };
        }

        private void Guardar()
        {
            if (!ValidarDatos(out decimal precioCosto, out decimal precioVenta, out int stockActual, out int stockMinimo))
                return;

            try
            {
                Producto producto = CrearObjeto(precioCosto, precioVenta, stockActual, stockMinimo);
                if (!esModificacion)
                {
                    productoLN.InsertarProducto(producto);
                    MessageBox.Show("Producto registrado correctamente.", "Productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    productoLN.ModificarProducto(producto);
                    MessageBox.Show("Producto modificado correctamente.", "Productos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ControladorExcepciones ex)
            {
                MessageBox.Show(ex.Message, "Validación de productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar producto:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

