<%@ Page Title="Mis Pedidos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisPedidos.aspx.cs" Inherits="ProyectoFacturaMarket_Web.Facturacion.MisPedidos" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
        <div>
            <h2 class="fw-bold mb-0"><i class="bi bi-receipt-cutoff text-success me-2"></i>Mis Pedidos</h2>
            <small class="text-muted">Consulta tu historial de compras y descarga tus comprobantes en PDF cuando lo necesites.</small>
        </div>
        <div class="d-flex gap-2">
            <a href="~/Default.aspx" runat="server" class="btn btn-fm-primary btn-sm">
                <i class="bi bi-basket2-fill me-1"></i>Ir al catálogo
            </a>
            <a href="~/Seguridad/MiPerfil.aspx" runat="server" class="btn btn-fm-outline btn-sm">
                <i class="bi bi-person-gear me-1"></i>Mi Perfil
            </a>
        </div>
    </div>

    <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert alert-warning mb-3">
        <asp:Label ID="lblMensaje" runat="server" />
    </asp:Panel>

    <!-- Resumen KPI del cliente -->
    <div class="row g-3 mb-4">
        <div class="col-md-4">
            <div class="fm-kpi-card">
                <div class="small text-muted fw-semibold">PEDIDOS REALIZADOS</div>
                <div class="fs-3 fw-bold"><asp:Label ID="lblTotalPedidos" runat="server" Text="0" /></div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="fm-kpi-card kpi-emerald">
                <div class="small text-muted fw-semibold">TOTAL COMPRADO</div>
                <div class="fs-3 fw-bold text-success">$<asp:Label ID="lblTotalComprado" runat="server" Text="0.00" /></div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="fm-kpi-card kpi-amber">
                <div class="small text-muted fw-semibold">ÚLTIMA COMPRA</div>
                <div class="fs-5 fw-bold text-dark mt-1"><asp:Label ID="lblUltimaCompra" runat="server" Text="Sin compras aún" /></div>
            </div>
        </div>
    </div>

    <!-- Lista de facturas del cliente -->
    <div class="fm-card mb-4">
        <div class="fm-card-header d-flex flex-wrap justify-content-between align-items-center gap-2">
            <span><i class="bi bi-clock-history text-success me-2"></i>Historial de Comprobantes</span>
            <div class="input-group input-group-sm" style="width:260px;">
                <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar por número..." />
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-fm-primary" OnClick="btnBuscar_Click" />
            </div>
        </div>
        <div class="p-3 table-responsive">
            <asp:GridView ID="gvPedidos" runat="server" AutoGenerateColumns="False" CssClass="table table-hover fm-table mb-0"
                GridLines="None" OnRowCommand="gvPedidos_RowCommand"
                EmptyDataText="Todavía no tienes compras registradas. Explora el catálogo para realizar tu primer pedido.">
                <Columns>
                    <asp:BoundField DataField="NumeroFactura" HeaderText="Comprobante" />
                    <asp:BoundField DataField="FechaFactura" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:TemplateField HeaderText="A nombre de">
                        <ItemTemplate><%# Eval("Cliente.NombreCliente") %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Descuento" HeaderText="Descuento" DataFormatString="${0:N2}" />
                    <asp:TemplateField HeaderText="Total Pagado">
                        <ItemTemplate>
                            <span class="fm-price-tag">$<%# Eval("TotalPagar", "{0:N2}") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:Button ID="btnVerDetalle" runat="server" Text="Ver detalle" CommandName="VerDetalle"
                                CommandArgument='<%# Eval("IDFactura") %>' CssClass="btn btn-sm btn-outline-primary me-1" />
                            <a href='<%# ResolveUrl("~/Facturacion/DescargarComprobante.aspx?id=" + Eval("IDFactura")) %>'
                               class="btn btn-sm btn-fm-emerald">
                                <i class="bi bi-file-earmark-pdf-fill me-1"></i>PDF
                            </a>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- Detalle de productos del pedido seleccionado -->
    <asp:Panel ID="pnlDetallePedido" runat="server" Visible="false" CssClass="fm-card">
        <div class="fm-card-header d-flex flex-wrap justify-content-between align-items-center gap-2">
            <span>
                <i class="bi bi-list-ul text-success me-2"></i>Detalle del Comprobante
                <strong><asp:Label ID="lblNumeroDetalle" runat="server" /></strong>
            </span>
            <asp:HyperLink ID="hlDescargarDetallePdf" runat="server" CssClass="btn btn-sm btn-fm-primary">
                <i class="bi bi-file-earmark-pdf-fill me-1"></i>Descargar Comprobante (PDF)
            </asp:HyperLink>
        </div>
        <div class="p-3 table-responsive">
            <asp:GridView ID="gvDetalles" runat="server" AutoGenerateColumns="False" CssClass="table table-sm fm-table mb-0" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="Descripcion" HeaderText="Producto" />
                    <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" DataFormatString="{0:N2}" />
                    <asp:BoundField DataField="PrecioUnitario" HeaderText="P. Unit." DataFormatString="${0:N2}" />
                    <asp:BoundField DataField="SubtotalLinea" HeaderText="Subtotal" DataFormatString="${0:N2}" />
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>
</asp:Content>
