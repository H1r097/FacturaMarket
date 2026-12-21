using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace ProyectoFacturaMarket.Estilos
{
    public static class TemaFacturaMarket
    {
        // Paleta unificada con la tienda Web de FacturaMarket
        public static readonly Color Primario = ColorTranslator.FromHtml("#0B5D51");
        public static readonly Color SecundarioHover = ColorTranslator.FromHtml("#0E7466");
        public static readonly Color PrimarioOscuro = ColorTranslator.FromHtml("#084940");
        public static readonly Color Acento = ColorTranslator.FromHtml("#F4B400");
        public static readonly Color FondoGeneral = ColorTranslator.FromHtml("#F4F6F8");
        public static readonly Color Superficie = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color FilaAlterna = ColorTranslator.FromHtml("#F8FAFC");
        public static readonly Color TextoPrincipal = ColorTranslator.FromHtml("#1E293B");
        public static readonly Color TextoSecundario = ColorTranslator.FromHtml("#64748B");
        public static readonly Color BordeSuave = ColorTranslator.FromHtml("#E2E8F0");
        public static readonly Color Peligro = ColorTranslator.FromHtml("#DC2626");
        public static readonly Color PeligroHover = ColorTranslator.FromHtml("#B91C1C");
        public static readonly Color Neutro = ColorTranslator.FromHtml("#E2E8F0");
        public static readonly Color NeutroHover = ColorTranslator.FromHtml("#CBD5E1");
        public static readonly Color HoverMenuSuave = ColorTranslator.FromHtml("#E6F4F1");

        // Tipografía base Segoe UI
        public static readonly Font FuenteTitulo = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static readonly Font FuenteSubtitulo = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font FuenteBase = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font FuenteBaseNegrita = new Font("Segoe UI", 9F, FontStyle.Bold);
        public static readonly Font FuenteCabeceraGrid = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font FuenteMenu = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FuenteToolStrip = new Font("Segoe UI", 8.5F, FontStyle.Bold);

        private static readonly RendererFacturaMarket RendererCompartido = new RendererFacturaMarket();
        private static readonly Lazy<Icon> IconoOficial = new Lazy<Icon>(CargarIconoAplicacion);

        public static Icon IconoAplicacion => IconoOficial.Value;

        private static Icon CargarIconoAplicacion()
        {
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                using (Stream stream = assembly.GetManifestResourceStream("ProyectoFacturaMarket.Imagenes.facturamarket.ico"))
                {
                    if (stream != null)
                        return new Icon(stream);
                }
            }
            catch
            {
                // Respaldo al ícono embebido en el ejecutable
            }

            try
            {
                return Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
                return null;
            }
        }

        public static void Aplicar(Form form)
        {
            if (form == null)
                return;

            form.SuspendLayout();
            try
            {
                if (IconoAplicacion != null)
                {
                    form.Icon = IconoAplicacion;
                }

                if (!EsExcluido(form))
                {
                    form.BackColor = FondoGeneral;
                    form.ForeColor = TextoPrincipal;
                }

                if (form.IsMdiContainer)
                {
                    foreach (Control ctrl in form.Controls)
                    {
                        if (ctrl is MdiClient mdiClient)
                        {
                            mdiClient.BackColor = FondoGeneral;
                        }
                    }
                }

                AplicarEnControles(form.Controls);
            }
            finally
            {
                form.ResumeLayout(true);
            }
        }

        private static void AplicarEnControles(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                if (control is MdiClient || EsExcluido(control))
                    continue;

                if (control is MenuStrip menuStrip)
                {
                    EstilizarMenuStrip(menuStrip);
                }
                else if (control is StatusStrip statusStrip)
                {
                    EstilizarStatusStrip(statusStrip);
                }
                else if (control is ToolStrip toolStrip)
                {
                    EstilizarToolStrip(toolStrip);
                }
                else if (control is DataGridView dgv)
                {
                    EstilizarDataGridView(dgv);
                }
                else if (control is Button boton)
                {
                    EstilizarBoton(boton);
                }
                else if (control is GroupBox grupo)
                {
                    grupo.BackColor = Superficie;
                    grupo.ForeColor = Primario;
                    grupo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else if (control is TableLayoutPanel tabla)
                {
                    tabla.BackColor = FondoGeneral;
                }
                else if (control is Panel panel)
                {
                    string nombre = (panel.Name ?? string.Empty).ToLowerInvariant();
                    bool contieneGrupos = panel.Controls.OfType<GroupBox>().Any();
                    if (contieneGrupos || nombre.Contains("grid") || nombre.Contains("fondo"))
                    {
                        panel.BackColor = FondoGeneral;
                    }
                    else if (nombre.Contains("top") || nombre.Contains("bottom") || nombre.Contains("card") || nombre.Contains("panel"))
                    {
                        panel.BackColor = Superficie;
                    }
                    else
                    {
                        panel.BackColor = FondoGeneral;
                    }
                    panel.ForeColor = TextoPrincipal;
                }
                else if (control is Label etiqueta)
                {
                    EstilizarLabel(etiqueta);
                }
                else if (control is TextBox cajaTexto)
                {
                    EstilizarTextBox(cajaTexto);
                }
                else if (control is ComboBox combo)
                {
                    combo.Font = FuenteBase;
                    combo.BackColor = Superficie;
                    combo.ForeColor = TextoPrincipal;
                    combo.FlatStyle = FlatStyle.Flat;
                }
                else if (control is NumericUpDown numeric)
                {
                    numeric.Font = FuenteBase;
                    numeric.BackColor = Superficie;
                    numeric.ForeColor = TextoPrincipal;
                    numeric.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (control is DateTimePicker dtp)
                {
                    dtp.Font = FuenteBase;
                }
                else if (control is CheckBox checkBox)
                {
                    bool tieneColorSemantico = EsColorSemantico(checkBox.ForeColor);
                    bool esNegrita = checkBox.Font != null && checkBox.Font.Bold;
                    checkBox.Font = esNegrita ? FuenteBaseNegrita : FuenteBase;
                    if (!tieneColorSemantico)
                        checkBox.ForeColor = TextoPrincipal;
                }
                else if (control is RadioButton radio)
                {
                    radio.Font = FuenteBase;
                    radio.ForeColor = TextoPrincipal;
                }

                if (control.HasChildren && !(control is DataGridView) && !(control is NumericUpDown))
                {
                    AplicarEnControles(control.Controls);
                }
            }
        }

        private static bool EsExcluido(Control control)
        {
            return control.Tag is string tag &&
                   string.Equals(tag, "NoTheme", StringComparison.OrdinalIgnoreCase);
        }

        private static bool EsColorSemantico(Color color)
        {
            return color == Color.DarkGreen ||
                   color == Color.DarkGoldenrod ||
                   color == Color.DarkRed ||
                   color == Color.SteelBlue ||
                   color == Color.DimGray ||
                   color == Peligro ||
                   color == Acento;
        }

        public static void EstilizarMenuStrip(MenuStrip menu)
        {
            menu.Renderer = RendererCompartido;
            menu.BackColor = Primario;
            menu.ForeColor = Color.White;
            menu.Font = FuenteMenu;
            menu.Padding = new Padding(8, 4, 8, 4);

            foreach (ToolStripItem item in menu.Items)
            {
                item.ForeColor = Color.White;
                item.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                item.Padding = new Padding(8, 3, 8, 3);

                if (item is ToolStripMenuItem menuItem)
                {
                    EstilizarSubItemsMenu(menuItem);
                }
            }
        }

        private static void EstilizarSubItemsMenu(ToolStripMenuItem padre)
        {
            if (padre.DropDown != null)
            {
                padre.DropDown.BackColor = Superficie;
                padre.DropDown.ForeColor = TextoPrincipal;
            }

            foreach (ToolStripItem subItem in padre.DropDownItems)
            {
                subItem.ForeColor = TextoPrincipal;
                subItem.BackColor = Superficie;
                subItem.Font = FuenteBase;

                if (subItem is ToolStripMenuItem subMenu && subMenu.DropDownItems.Count > 0)
                {
                    EstilizarSubItemsMenu(subMenu);
                }
            }
        }

        public static void EstilizarStatusStrip(StatusStrip status)
        {
            status.Renderer = RendererCompartido;
            status.BackColor = Primario;
            status.ForeColor = Color.White;
            status.SizingGrip = false;
            status.Padding = new Padding(8, 2, 8, 2);

            foreach (ToolStripItem item in status.Items)
            {
                item.ForeColor = Color.White;
                item.Font = FuenteBase;
            }
        }

        public static void EstilizarToolStrip(ToolStrip strip)
        {
            strip.Renderer = RendererCompartido;
            strip.BackColor = Primario;
            strip.ForeColor = Color.White;
            strip.GripStyle = ToolStripGripStyle.Hidden;

            foreach (ToolStripItem item in strip.Items)
            {
                if (item is ToolStripButton btn)
                {
                    btn.ForeColor = Color.White;
                    btn.Font = FuenteToolStrip;
                }
                else
                {
                    item.ForeColor = Color.White;
                }
            }
        }

        public static void EstilizarDataGridView(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 28;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                row.Height = 28;
            }

            dgv.BackgroundColor = Superficie;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BordeSuave;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 36;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Primario;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = FuenteCabeceraGrid;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primario;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);

            dgv.DefaultCellStyle.BackColor = Superficie;
            dgv.DefaultCellStyle.ForeColor = TextoPrincipal;
            dgv.DefaultCellStyle.Font = FuenteBase;
            dgv.DefaultCellStyle.SelectionBackColor = SecundarioHover;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = FilaAlterna;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextoPrincipal;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = SecundarioHover;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
        }

        public static void EstilizarBoton(Button boton)
        {
            string texto = (boton.Text ?? string.Empty).Trim().ToLowerInvariant();
            string nombre = (boton.Name ?? string.Empty).Trim().ToLowerInvariant();

            boton.FlatStyle = FlatStyle.Flat;
            boton.UseVisualStyleBackColor = false;
            boton.Cursor = Cursors.Hand;

            bool esGrande = boton.Font != null && boton.Font.Size >= 9.5F;
            boton.Font = esGrande
                ? new Font("Segoe UI", boton.Font.Size, FontStyle.Bold)
                : FuenteBaseNegrita;

            if (EsBotonPeligro(texto, nombre))
            {
                boton.BackColor = Peligro;
                boton.ForeColor = Color.White;
                boton.FlatAppearance.BorderSize = 0;
                boton.FlatAppearance.MouseOverBackColor = PeligroHover;
                boton.FlatAppearance.MouseDownBackColor = PeligroHover;
            }
            else if (EsBotonNeutro(texto, nombre))
            {
                boton.BackColor = Neutro;
                boton.ForeColor = TextoPrincipal;
                boton.FlatAppearance.BorderSize = 1;
                boton.FlatAppearance.BorderColor = NeutroHover;
                boton.FlatAppearance.MouseOverBackColor = NeutroHover;
                boton.FlatAppearance.MouseDownBackColor = NeutroHover;
            }
            else
            {
                boton.BackColor = Primario;
                boton.ForeColor = Color.White;
                boton.FlatAppearance.BorderSize = 0;
                boton.FlatAppearance.MouseOverBackColor = SecundarioHover;
                boton.FlatAppearance.MouseDownBackColor = PrimarioOscuro;
            }
        }

        private static bool EsBotonPeligro(string texto, string nombre)
        {
            string[] palabras = { "eliminar", "quitar", "borrar" };
            return palabras.Any(p => texto.Contains(p) || nombre.Contains(p));
        }

        private static bool EsBotonNeutro(string texto, string nombre)
        {
            string[] palabras = { "cancelar", "limpiar", "cerrar", "salir", "refrescar" };
            return palabras.Any(p => texto.Contains(p) || nombre.Contains(p));
        }

        private static void EstilizarLabel(Label etiqueta)
        {
            float tamano = etiqueta.Font != null ? etiqueta.Font.Size : 9F;
            bool esNegrita = etiqueta.Font != null && etiqueta.Font.Bold;
            bool esGrisSecundario = etiqueta.ForeColor == SystemColors.GrayText || etiqueta.ForeColor == TextoSecundario;
            bool esSemantico = EsColorSemantico(etiqueta.ForeColor);

            if (tamano >= 13.5F)
            {
                etiqueta.Font = FuenteTitulo;
                if (!esSemantico)
                    etiqueta.ForeColor = Primario;
            }
            else if (tamano >= 11.5F)
            {
                etiqueta.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                if (!esSemantico)
                    etiqueta.ForeColor = Primario;
            }
            else if (tamano >= 10F && esNegrita)
            {
                etiqueta.Font = FuenteSubtitulo;
                if (!esSemantico)
                    etiqueta.ForeColor = TextoPrincipal;
            }
            else if (esGrisSecundario)
            {
                etiqueta.Font = FuenteBase;
                etiqueta.ForeColor = TextoSecundario;
            }
            else
            {
                etiqueta.Font = esNegrita ? FuenteBaseNegrita : FuenteBase;
                if (!esSemantico)
                    etiqueta.ForeColor = TextoPrincipal;
            }
        }

        private static void EstilizarTextBox(TextBox caja)
        {
            string nombre = (caja.Name ?? string.Empty).ToLowerInvariant();
            bool esTotal = nombre.Contains("total");

            caja.BorderStyle = BorderStyle.FixedSingle;
            if (esTotal)
            {
                caja.Font = FuenteSubtitulo;
                caja.BackColor = HoverMenuSuave;
                caja.ForeColor = Primario;
            }
            else
            {
                caja.Font = FuenteBase;
                caja.BackColor = caja.ReadOnly ? FilaAlterna : Superficie;
                caja.ForeColor = TextoPrincipal;
            }
        }
    }

    public class RendererFacturaMarket : ToolStripProfessionalRenderer
    {
        public RendererFacturaMarket() : base(new TablaColoresFacturaMarket())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is ToolStripDropDown)
            {
                using (Pen pen = new Pen(TemaFacturaMarket.BordeSuave))
                {
                    Rectangle rect = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
                    e.Graphics.DrawRectangle(pen, rect);
                }
            }
        }

        protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
        {
            Rectangle rect = new Rectangle(2, 2, e.Item.Width - 4, e.Item.Height - 4);
            if (e.Item.Pressed)
            {
                using (SolidBrush brush = new SolidBrush(TemaFacturaMarket.PrimarioOscuro))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            }
            else if (e.Item.Selected)
            {
                using (SolidBrush brush = new SolidBrush(TemaFacturaMarket.SecundarioHover))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Rectangle rect = new Rectangle(2, 1, e.Item.Width - 4, e.Item.Height - 2);
            bool esDropDown = e.ToolStrip is ToolStripDropDown;

            if (esDropDown)
            {
                Color fondo = e.Item.Selected ? TemaFacturaMarket.HoverMenuSuave : TemaFacturaMarket.Superficie;
                using (SolidBrush brush = new SolidBrush(fondo))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            }
            else
            {
                if (e.Item.Pressed || e.Item.Selected)
                {
                    using (SolidBrush brush = new SolidBrush(TemaFacturaMarket.SecundarioHover))
                    {
                        e.Graphics.FillRectangle(brush, rect);
                    }
                }
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.ToolStrip is ToolStripDropDown)
            {
                e.TextColor = e.Item.Selected ? TemaFacturaMarket.Primario : TemaFacturaMarket.TextoPrincipal;
            }
            else
            {
                e.TextColor = Color.White;
            }

            base.OnRenderItemText(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            if (e.ToolStrip is ToolStripDropDown)
            {
                using (Pen pen = new Pen(TemaFacturaMarket.BordeSuave))
                {
                    int y = e.Item.Height / 2;
                    e.Graphics.DrawLine(pen, 8, y, e.Item.Width - 8, y);
                }
            }
            else if (e.Vertical)
            {
                using (Pen pen = new Pen(TemaFacturaMarket.SecundarioHover))
                {
                    int x = e.Item.Width / 2;
                    e.Graphics.DrawLine(pen, x, 4, x, e.Item.Height - 4);
                }
            }
            else
            {
                using (Pen pen = new Pen(TemaFacturaMarket.SecundarioHover))
                {
                    int y = e.Item.Height / 2;
                    e.Graphics.DrawLine(pen, 10, y, e.Item.Width - 10, y);
                }
            }
        }

        private sealed class TablaColoresFacturaMarket : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => TemaFacturaMarket.Primario;
            public override Color MenuStripGradientEnd => TemaFacturaMarket.Primario;
            public override Color ToolStripGradientBegin => TemaFacturaMarket.Primario;
            public override Color ToolStripGradientMiddle => TemaFacturaMarket.Primario;
            public override Color ToolStripGradientEnd => TemaFacturaMarket.Primario;
            public override Color StatusStripGradientBegin => TemaFacturaMarket.Primario;
            public override Color StatusStripGradientEnd => TemaFacturaMarket.Primario;
            public override Color ToolStripDropDownBackground => TemaFacturaMarket.Superficie;
            public override Color ImageMarginGradientBegin => TemaFacturaMarket.Superficie;
            public override Color ImageMarginGradientMiddle => TemaFacturaMarket.Superficie;
            public override Color ImageMarginGradientEnd => TemaFacturaMarket.Superficie;
            public override Color MenuItemSelected => TemaFacturaMarket.SecundarioHover;
            public override Color MenuItemSelectedGradientBegin => TemaFacturaMarket.SecundarioHover;
            public override Color MenuItemSelectedGradientEnd => TemaFacturaMarket.SecundarioHover;
            public override Color MenuItemPressedGradientBegin => TemaFacturaMarket.SecundarioHover;
            public override Color MenuItemPressedGradientEnd => TemaFacturaMarket.SecundarioHover;
            public override Color MenuItemBorder => TemaFacturaMarket.SecundarioHover;
            public override Color MenuBorder => TemaFacturaMarket.BordeSuave;
        }
    }
}
