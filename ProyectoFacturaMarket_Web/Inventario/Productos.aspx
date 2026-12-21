<%@ Page Title="Productos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Productos.aspx.cs" Inherits="ProyectoFacturaMarket_Web.Inventario.Productos" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mb-3">
        <h2 class="fw-bold mb-0"><i class="bi bi-bag-check-fill text-success me-2"></i>Catálogo de Productos</h2>
        <small class="text-muted">Administra precios, categorías y niveles de stock de tu minimarket.</small>
    </div>

    <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert mb-3">
        <asp:Label ID="lblMensaje" runat="server" />
    </asp:Panel>

    <div class="row g-4">
        <div class="col-lg-4">
            <div class="fm-card p-3 p-md-4">
                <h5 class="fw-bold mb-3">Datos del Producto</h5>
                <asp:HiddenField ID="hfIdProducto" runat="server" Value="0" />
                <asp:HiddenField ID="hfImagenUrl" runat="server" Value="" />

                <div class="mb-3">
                    <label class="form-label fw-semibold">Nombre del Producto</label>
                    <asp:TextBox ID="txtNombreProducto" runat="server" CssClass="form-control" MaxLength="150" placeholder="Ej. Arroz 1 kg" />
                </div>

                <div class="mb-3">
                    <label class="form-label fw-semibold">Categoría</label>
                    <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="form-select" />
                </div>

                <div class="row g-2 mb-3">
                    <div class="col-6">
                        <label class="form-label fw-semibold">Precio Costo ($)</label>
                        <asp:TextBox ID="txtPrecioCosto" runat="server" CssClass="form-control" placeholder="0.00" />
                    </div>
                    <div class="col-6">
                        <label class="form-label fw-semibold">Precio Venta ($)</label>
                        <asp:TextBox ID="txtPrecioVenta" runat="server" CssClass="form-control" placeholder="0.00" />
                    </div>
                </div>

                <div class="row g-2 mb-3">
                    <div class="col-6">
                        <label class="form-label fw-semibold">Stock Actual</label>
                        <asp:TextBox ID="txtStockActual" runat="server" CssClass="form-control" TextMode="Number" min="0" step="1" placeholder="0" />
                    </div>
                    <div class="col-6">
                        <label class="form-label fw-semibold">Stock Mínimo</label>
                        <asp:TextBox ID="txtStockMinimo" runat="server" CssClass="form-control" TextMode="Number" min="0" step="1" placeholder="0" />
                    </div>
                </div>

                <div class="mb-4">
                    <label class="form-label fw-semibold">Imagen del Producto</label>
                    <asp:FileUpload ID="fuImagenProducto" runat="server" CssClass="form-control form-control-sm" accept=".jpg,.jpeg,.png,.webp" />
                    <div class="form-text">Formatos permitidos: JPG, JPEG, PNG o WEBP (máx. 2 MB).</div>
                    <asp:Panel ID="pnlPreviewImagen" runat="server" Visible="false" CssClass="mt-2 d-flex align-items-center gap-2 p-2 border rounded bg-light">
                        <asp:Image ID="imgPreviewProducto" runat="server" CssClass="fm-thumb-sm" AlternateText="Vista previa" />
                        <span class="small text-muted">Imagen actual del producto</span>
                    </asp:Panel>
                </div>

                <div class="d-grid gap-2">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar Producto" CssClass="btn btn-fm-primary" OnClick="btnGuardar_Click" />
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar / Nuevo" CssClass="btn btn-outline-secondary" OnClick="btnLimpiar_Click" />
                </div>
            </div>
        </div>

        <div class="col-lg-8">
            <div class="fm-card">
                <div class="fm-card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                    <span>Productos Activos</span>
                    <div class="input-group input-group-sm" style="width:240px;">
                        <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar producto..." />
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-fm-primary" OnClick="btnBuscar_Click" />
                    </div>
                </div>
                <div class="p-3 table-responsive">
                    <asp:GridView ID="gvProductos" runat="server" AutoGenerateColumns="False" CssClass="table table-hover fm-table mb-0"
                        GridLines="None" OnRowCommand="gvProductos_RowCommand" EmptyDataText="No hay productos registrados.">
                        <Columns>
                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <img src='<%# ResolveUrl(ObtenerImagen(Eval("ImagenUrl") as string, Eval("NombreProducto").ToString(), Eval("NombreCategoria").ToString())) %>'
                                         alt='<%# Eval("NombreProducto") %>' class="fm-thumb-sm" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="NombreProducto" HeaderText="Producto" />
                            <asp:BoundField DataField="NombreCategoria" HeaderText="Categoría" />
                            <asp:TemplateField HeaderText="Precio">
                                <ItemTemplate>
                                    <span class="fm-price-tag">$<%# Eval("PrecioVenta", "{0:N2}") %></span>
                                    <div class="small text-muted">Costo: $<%# Eval("PrecioCosto", "{0:N2}") %></div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="StockActual" HeaderText="Stock" DataFormatString="{0:N0}" />
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <asp:Button ID="btnEditar" runat="server" Text="Editar" CommandName="EditarProducto"
                                        CommandArgument='<%# Eval("IDProducto") %>' CssClass="btn btn-sm btn-outline-primary me-1" />
                                    <asp:Button ID="btnEliminar" runat="server" Text="Desactivar" CommandName="DesactivarProducto"
                                        CommandArgument='<%# Eval("IDProducto") %>' CssClass="btn btn-sm btn-outline-danger"
                                        OnClientClick="return confirm('¿Desea desactivar este producto?');" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
