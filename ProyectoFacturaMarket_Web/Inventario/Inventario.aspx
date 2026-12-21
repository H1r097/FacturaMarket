<%@ Page Title="Inventario y Alertas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Inventario.aspx.cs" Inherits="ProyectoFacturaMarket_Web.Inventario.Inventario" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
        <div>
            <h2 class="fw-bold mb-0"><i class="bi bi-boxes text-success me-2"></i>Control de Inventario y Alertas</h2>
            <small class="text-muted">Monitorea existencias en tiempo real por producto y categoría.</small>
        </div>
        <asp:Button ID="btnRefrescar" runat="server" Text="Refrescar" CssClass="btn btn-fm-primary btn-sm" OnClick="btnRefrescar_Click" />
    </div>

    <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert alert-warning mb-3">
        <asp:Label ID="lblMensaje" runat="server" />
    </asp:Panel>

    <!-- Tarjetas KPI -->
    <div class="row g-3 mb-4">
        <div class="col-sm-6 col-lg-3">
            <div class="fm-kpi-card">
                <div class="small text-muted fw-semibold">TOTAL PRODUCTOS</div>
                <div class="fs-3 fw-bold"><asp:Label ID="lblTotalProductos" runat="server" Text="0" /></div>
            </div>
        </div>
        <div class="col-sm-6 col-lg-3">
            <div class="fm-kpi-card kpi-emerald">
                <div class="small text-muted fw-semibold">STOCK NORMAL</div>
                <div class="fs-3 fw-bold text-success"><asp:Label ID="lblStockNormal" runat="server" Text="0" /></div>
            </div>
        </div>
        <div class="col-sm-6 col-lg-3">
            <div class="fm-kpi-card kpi-amber">
                <div class="small text-muted fw-semibold">STOCK BAJO</div>
                <div class="fs-3 fw-bold text-warning"><asp:Label ID="lblStockBajo" runat="server" Text="0" /></div>
            </div>
        </div>
        <div class="col-sm-6 col-lg-3">
            <div class="fm-kpi-card kpi-danger">
                <div class="small text-muted fw-semibold">AGOTADOS</div>
                <div class="fs-3 fw-bold text-danger"><asp:Label ID="lblAgotados" runat="server" Text="0" /></div>
            </div>
        </div>
    </div>

    <!-- Filtros y Tabla de Existencias -->
    <div class="fm-card">
        <div class="fm-card-header d-flex flex-wrap justify-content-between align-items-center gap-2">
            <span>Existencias por Producto</span>
            <div class="d-flex gap-2 flex-wrap">
                <asp:DropDownList ID="ddlFiltroCategoria" runat="server" CssClass="form-select form-select-sm" style="width:190px;" AutoPostBack="true" OnSelectedIndexChanged="Filtros_Changed" />
                <div class="input-group input-group-sm" style="width:240px;">
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar producto..." />
                    <asp:Button ID="btnBuscar" runat="server" Text="Filtrar" CssClass="btn btn-fm-primary" OnClick="Filtros_Changed" />
                </div>
            </div>
        </div>
        <div class="p-3 table-responsive">
            <asp:GridView ID="gvInventario" runat="server" AutoGenerateColumns="False" CssClass="table table-hover fm-table mb-0"
                GridLines="None" OnRowDataBound="gvInventario_RowDataBound" EmptyDataText="No existen productos para los filtros seleccionados.">
                <Columns>
                    <asp:TemplateField HeaderText="">
                        <ItemTemplate>
                            <img src='<%# ResolveUrl(ObtenerImagen(Eval("ImagenUrl") as string, Eval("NombreProducto").ToString(), Eval("NombreCategoria").ToString())) %>'
                                 alt='<%# Eval("NombreProducto") %>' class="fm-thumb-sm" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="NombreProducto" HeaderText="Producto" />
                    <asp:BoundField DataField="NombreCategoria" HeaderText="Categoría" />
                    <asp:TemplateField HeaderText="Precio Venta">
                        <ItemTemplate><span class="fm-price-tag">$<%# Eval("PrecioVenta", "{0:N2}") %></span></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="StockActual" HeaderText="Stock Actual" DataFormatString="{0:N0}" />
                    <asp:BoundField DataField="StockMinimo" HeaderText="Stock Mínimo" DataFormatString="{0:N0}" />
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <span class='badge <%# ObtenerClaseBadge(Eval("EstadoStock").ToString()) %>'>
                                <%# Eval("EstadoStock") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
