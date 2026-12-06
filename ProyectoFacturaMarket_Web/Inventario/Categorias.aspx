<%@ Page Title="Categorías" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Categorias.aspx.cs" Inherits="ProyectoFacturaMarket_Web.Inventario.Categorias" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mb-3">
        <h2 class="fw-bold mb-0"><i class="bi bi-tags-fill text-success me-2"></i>Administración de Categorías</h2>
        <small class="text-muted">Organiza los pasillos y secciones de tu minimarket.</small>
    </div>

    <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert mb-3">
        <asp:Label ID="lblMensaje" runat="server" />
    </asp:Panel>

    <div class="row g-4">
        <div class="col-lg-4">
            <div class="fm-card p-3 p-md-4">
                <h5 class="fw-bold mb-3">Datos de la Categoría</h5>
                <asp:HiddenField ID="hfIdCategoria" runat="server" Value="0" />

                <div class="mb-3">
                    <label class="form-label fw-semibold">Nombre de Categoría</label>
                    <asp:TextBox ID="txtNombreCategoria" runat="server" CssClass="form-control" placeholder="Ej. Bebidas, Lácteos..." MaxLength="100" />
                </div>

                <div class="d-grid gap-2">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar Categoría" CssClass="btn btn-fm-primary" OnClick="btnGuardar_Click" />
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar / Nuevo" CssClass="btn btn-outline-secondary" OnClick="btnLimpiar_Click" />
                </div>
            </div>
        </div>

        <div class="col-lg-8">
            <div class="fm-card">
                <div class="fm-card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                    <span>Categorías Activas</span>
                    <div class="input-group input-group-sm" style="width:240px;">
                        <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar categoría..." />
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-fm-primary" OnClick="btnBuscar_Click" />
                    </div>
                </div>
                <div class="p-3 table-responsive">
                    <asp:GridView ID="gvCategorias" runat="server" AutoGenerateColumns="False" CssClass="table table-hover fm-table mb-0"
                        GridLines="None" OnRowCommand="gvCategorias_RowCommand" EmptyDataText="No hay categorías registradas.">
                        <Columns>
                            <asp:BoundField DataField="IDCategoria" HeaderText="ID" />
                            <asp:BoundField DataField="NombreCategoria" HeaderText="Categoría" />
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <asp:Button ID="btnEditar" runat="server" Text="Editar" CommandName="EditarCategoria"
                                        CommandArgument='<%# Eval("IDCategoria") %>' CssClass="btn btn-sm btn-outline-primary me-1" />
                                    <asp:Button ID="btnEliminar" runat="server" Text="Desactivar" CommandName="DesactivarCategoria"
                                        CommandArgument='<%# Eval("IDCategoria") %>' CssClass="btn btn-sm btn-outline-danger"
                                        OnClientClick="return confirm('¿Desea desactivar esta categoría?');" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

