using Controlador;
using Controlador.Inventario;
using Entidades.Inventario;
using ProyectoFacturaMarket_Web.Seguridad;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFacturaMarket_Web.Inventario
{
    public partial class Productos : Page
    {
        private const int TamanoMaximoBytes = 2 * 1024 * 1024; // 2 MB
        private static readonly string[] ExtensionesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly CategoriaLN categoriaLN = new CategoriaLN();
        private readonly ProductoLN productoLN = new ProductoLN();

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!SesionWeb.EsAdmin)
            {
                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SesionWeb.EsAdmin)
                return;

            if (!IsPostBack)
            {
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
            if (!int.TryParse(txtStockActual.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int stockActual))
            {
                MostrarMensaje("Ingrese un stock actual entero válido.", false);
                return;
            }
            if (!int.TryParse(txtStockMinimo.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int stockMinimo))
            {
                MostrarMensaje("Ingrese un stock mínimo entero válido.", false);
                return;
            }

            try
            {
                int id = Convert.ToInt32(hfIdProducto.Value);
                Producto existente = id > 0 ? productoLN.ObtenerPorId(id) : null;

                string imagenUrl = !string.IsNullOrWhiteSpace(hfImagenUrl.Value)
                    ? hfImagenUrl.Value.Trim()
                    : (existente != null ? existente.ImagenUrl : null);

                if (fuImagenProducto.HasFile)
                {
                    if (!IntentarGuardarImagenSubida(out string rutaGuardada, out string errorImagen))
                    {
                        MostrarMensaje(errorImagen, false);
                        return;
                    }
                    imagenUrl = rutaGuardada;
                }

                Producto prod = new Producto
                {
                    IDProducto = id,
                    NombreProducto = txtNombreProducto.Text,
                    IDCategoria = idCategoria,
                    PrecioCosto = precioCosto,
                    PrecioVenta = precioVenta,
                    StockActual = stockActual,
                    StockMinimo = stockMinimo,
                    AplicaIva = existente != null && existente.AplicaIva,
                    Estado = true,
                    ImagenUrl = imagenUrl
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
            if (!SesionWeb.EsAdmin)
                return;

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
                    txtStockActual.Text = prod.StockActual.ToString("0", CultureInfo.InvariantCulture);
                    txtStockMinimo.Text = prod.StockMinimo.ToString("0", CultureInfo.InvariantCulture);
                    hfImagenUrl.Value = prod.ImagenUrl ?? string.Empty;
                    string categoriaNombre = prod.Categoria == null ? string.Empty : prod.Categoria.NombreCategoria;
                    string rutaPreview = CatalogoImagenes.ObtenerRutaConRespaldo(prod.ImagenUrl, prod.NombreProducto, categoriaNombre);
                    imgPreviewProducto.ImageUrl = ResolveUrl("~/" + rutaPreview.TrimStart('~', '/'));
                    pnlPreviewImagen.Visible = true;
                }
            }
            else if (e.CommandName == "DesactivarProducto")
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

        private bool IntentarGuardarImagenSubida(out string rutaRelativa, out string mensajeError)
        {
            rutaRelativa = null;
            mensajeError = null;

            string nombreOriginal = fuImagenProducto.FileName ?? string.Empty;
            string extension = Path.GetExtension(nombreOriginal).ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(extension) || !ExtensionesPermitidas.Contains(extension))
            {
                mensajeError = "Formato de imagen no permitido. Usa archivos .jpg, .jpeg, .png o .webp.";
                return false;
            }

            if (fuImagenProducto.PostedFile == null || fuImagenProducto.PostedFile.ContentLength <= 0)
            {
                mensajeError = "El archivo de imagen seleccionado está vacío.";
                return false;
            }

            if (fuImagenProducto.PostedFile.ContentLength > TamanoMaximoBytes)
            {
                mensajeError = "La imagen supera el tamaño máximo permitido de 2 MB.";
                return false;
            }

            string carpetaRelativa = "~/Content/img/productos/";
            string carpetaFisica = Server.MapPath(carpetaRelativa);
            if (!Directory.Exists(carpetaFisica))
                Directory.CreateDirectory(carpetaFisica);

            string nombreUnico = "prod_" + Guid.NewGuid().ToString("N") + extension;
            string rutaFisica = Path.Combine(carpetaFisica, nombreUnico);
            fuImagenProducto.SaveAs(rutaFisica);

            rutaRelativa = carpetaRelativa + nombreUnico;
            return true;
        }

        protected string ObtenerImagen(string imagenUrl, string nombreProducto, string nombreCategoria)
        {
            string ruta = CatalogoImagenes.ObtenerRutaConRespaldo(imagenUrl, nombreProducto, nombreCategoria);
            return ResolveUrl("~/" + ruta.TrimStart('~', '/'));
        }

        private void LimpiarFormulario()
        {
            hfIdProducto.Value = "0";
            hfImagenUrl.Value = string.Empty;
            txtNombreProducto.Text = string.Empty;
            txtPrecioCosto.Text = string.Empty;
            txtPrecioVenta.Text = string.Empty;
            txtStockActual.Text = string.Empty;
            txtStockMinimo.Text = string.Empty;
            pnlPreviewImagen.Visible = false;
            imgPreviewProducto.ImageUrl = string.Empty;
        }

        private void MostrarMensaje(string mensaje, bool esExito)
        {
            pnlMensaje.Visible = true;
            lblMensaje.Text = mensaje;
            pnlMensaje.CssClass = esExito ? "alert alert-success mb-3" : "alert alert-warning mb-3";
        }
    }
}
