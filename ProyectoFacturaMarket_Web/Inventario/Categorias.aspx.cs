using Controlador;
using Controlador.Inventario;
using Entidades.Inventario;
using ProyectoFacturaMarket_Web.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFacturaMarket_Web.Inventario
{
    public partial class Categorias : Page
    {
        private readonly CategoriaLN categoriaLN = new CategoriaLN();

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
            }
        }

        private void CargarCategorias()
        {
            try
            {
                gvCategorias.DataSource = categoriaLN.ListarCategorias(txtBuscar.Text.Trim());
                gvCategorias.DataBind();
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
            int id = Convert.ToInt32(hfIdCategoria.Value);

            try
            {
                Categoria cat = new Categoria
                {
                    IDCategoria = id,
                    NombreCategoria = txtNombreCategoria.Text,
                    Estado = true
                };

                if (id == 0)
                {
                    categoriaLN.InsertarCategoria(cat);
                    MostrarMensaje("Categoría registrada correctamente.", true);
                }
                else
                {
                    categoriaLN.ModificarCategoria(cat);
                    MostrarMensaje("Categoría actualizada correctamente.", true);
                }

                LimpiarFormulario();
                CargarCategorias();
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
            CargarCategorias();
        }

        protected void gvCategorias_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditarCategoria")
            {
                List<Categoria> lista = categoriaLN.ListarCategorias();
                Categoria cat = lista.FirstOrDefault(c => c.IDCategoria == id);
                if (cat != null)
                {
                    hfIdCategoria.Value = cat.IDCategoria.ToString();
                    txtNombreCategoria.Text = cat.NombreCategoria;
                }
            }
            else if (e.CommandName == "DesactivarCategoria" && SesionWeb.EsAdmin)
            {
                try
                {
                    categoriaLN.DesactivarCategoria(id);
                    MostrarMensaje("Categoría desactivada correctamente.", true);
                    LimpiarFormulario();
                    CargarCategorias();
                }
                catch (ControladorExcepciones ex)
                {
                    MostrarMensaje(ex.Message, false);
                }
            }
        }

        private void LimpiarFormulario()
        {
            hfIdCategoria.Value = "0";
            txtNombreCategoria.Text = string.Empty;
        }

        private void MostrarMensaje(string mensaje, bool esExito)
        {
            pnlMensaje.Visible = true;
            lblMensaje.Text = mensaje;
            pnlMensaje.CssClass = esExito ? "alert alert-success mb-3" : "alert alert-warning mb-3";
        }
    }
}

