using Controlador;
using Controlador.Inventario;
using Entidades.Inventario;
using ProyectoFacturaMarket_Web.Seguridad;
using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFacturaMarket_Web.Inventario
{
    public partial class Productos : Page
    {
        private readonly CategoriaLN categoriaLN = new CategoriaLN();
        private readonly ProductoLN productoLN = new ProductoLN();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bool esAdmin = SesionWeb.EsAdmin;
                btnGuardar.Enabled = esAdmin;
                if (!esAdmin)
                    MostrarMensaje("Solo el rol Administrador puede modificar el catálogo de productos.", false);

                CargarCategorias();
                CargarProductos();
            }
        }

        private void CargarCategorias()
        {
            try
            {
                ddlCategoria.DataSource = categoriaLN.ListarCategorias();
                ddlCategoria.DataTextField = "NombreCategoria";
                ddlCategoria.DataValueField = "IDCategoria";
                ddlCategoria.DataBind();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        private void CargarProductos()
        {
            try
            {
                gvProductos.DataSource = productoLN.ListarProductosVista(txtBuscar.Text.Trim());
                gvProductos.DataBind();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!SesionWeb.EsAdmin)
                return;

            pnlMensaje.Visible = false;

            if (!int.TryParse(ddlCategoria.SelectedValue, out int idCategoria) || idCategoria <= 0)
            {
                MostrarMensaje("Seleccione una categoría activa.", false);
                return;
            }
            if (!decimal.TryParse(txtPrecioCosto.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal precioCosto))
            {
                MostrarMensaje("Ingrese un precio de costo válido.", false);
                return;
            }
            if (!decimal.TryParse(txtPrecioVenta.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal precioVenta))
            {
                MostrarMensaje("Ingrese un precio de venta válido.", false);
                return;
            }
            if (!decimal.TryParse(txtStockActual.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal stockActual))
            {
                MostrarMensaje("Ingrese un stock actual válido.", false);
                return;
            }
            if (!decimal.TryParse(txtStockMinimo.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal stockMinimo))
            {
                MostrarMensaje("Ingrese un stock mínimo válido.", false);
                return;
            }

            try
            {
                int id = Convert.ToInt32(hfIdProducto.Value);
                Producto prod = new Producto
                {
                    IDProducto = id,
                    NombreProducto = txtNombreProducto.Text,
                    IDCategoria = idCategoria,
                    PrecioCosto = precioCosto,
                    PrecioVenta = precioVenta,
                    StockActual = stockActual,
                    StockMinimo = stockMinimo,
                    AplicaIva = chkAplicaIva.Checked,
                    Estado = true
                };

                if (id == 0)
                {
                    productoLN.InsertarProducto(prod);
                    MostrarMensaje("Producto registrado correctamente.", true);
                }
                else
                {
                    productoLN.ModificarProducto(prod);
                    MostrarMensaje("Producto actualizado correctamente.", true);
                }

                LimpiarFormulario();
                CargarProductos();
            }
            catch (ControladorExcepciones ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
            LimpiarFormulario();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarProductos();
        }

        protected void gvProductos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditarProducto")
            {
                Producto prod = productoLN.ObtenerPorId(id);
                if (prod != null)
                {
                    hfIdProducto.Value = prod.IDProducto.ToString();
                    txtNombreProducto.Text = prod.NombreProducto;
                    if (ddlCategoria.Items.FindByValue(prod.IDCategoria.ToString()) != null)
                        ddlCategoria.SelectedValue = prod.IDCategoria.ToString();
                    txtPrecioCosto.Text = prod.PrecioCosto.ToString("N2", CultureInfo.CurrentCulture);
                    txtPrecioVenta.Text = prod.PrecioVenta.ToString("N2", CultureInfo.CurrentCulture);
                    txtStockActual.Text = prod.StockActual.ToString(CultureInfo.CurrentCulture);
                    txtStockMinimo.Text = prod.StockMinimo.ToString(CultureInfo.CurrentCulture);
                    chkAplicaIva.Checked = prod.AplicaIva;
                }
            }
            else if (e.CommandName == "DesactivarProducto" && SesionWeb.EsAdmin)
            {
                try
                {
                    productoLN.DesactivarProducto(id);
                    MostrarMensaje("Producto desactivado correctamente.", true);
                    LimpiarFormulario();
                    CargarProductos();
                }
                catch (ControladorExcepciones ex)
                {
                    MostrarMensaje(ex.Message, false);
                }
            }
        }

        private void LimpiarFormulario()
        {
            hfIdProducto.Value = "0";
            txtNombreProducto.Text = string.Empty;
            txtPrecioCosto.Text = string.Empty;
            txtPrecioVenta.Text = string.Empty;
            txtStockActual.Text = string.Empty;
            txtStockMinimo.Text = string.Empty;
            chkAplicaIva.Checked = false;
        }

        private void MostrarMensaje(string mensaje, bool esExito)
        {
            pnlMensaje.Visible = true;
            lblMensaje.Text = mensaje;
            pnlMensaje.CssClass = esExito ? "alert alert-success mb-3" : "alert alert-warning mb-3";
        }
    }
}
