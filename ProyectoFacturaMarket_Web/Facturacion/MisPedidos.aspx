<%@ Page Title="Mis Pedidos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisPedidos.aspx.cs" Inherits="ProyectoFacturaMarket_Web.Facturacion.MisPedidos" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Encabezado tipo banner moderno alineado con Default y Login -->
    <section class="fm-page-hero mb-4">
        <div class="d-flex flex-wrap justify-content-between align-items-center gap-3">
            <div class="d-flex align-items-center gap-3">
                <span class="fm-page-hero-icon">
                    <i class="bi bi-receipt-cutoff"></i>
                </span>
                <div>
                    <span class="fm-hero-badge mb-1"><i class="bi bi-bag-heart-fill me-1"></i>Historial de compras</span>
                    <h2 class="fw-bold mb-1">Mis Pedidos</h2>
                    <p class="mb-0 small opacity-90">Consulta tus compras realizadas, revisa el detalle de cada factura y descarga tus comprobantes en PDF.</p>
                </div>
            </div>
            <div class="d-flex gap-2 flex-wrap">
                <a href="~/Default.aspx" runat="server" class="btn btn-fm-amber px-3">
                    <i class="bi bi-basket2-fill me-1"></i>Ir al catálogo
                </a>
                <a href="~/Seguridad/MiPerfil.aspx" runat="server" class="btn btn-outline-light px-3">
                    <i class="bi bi-person-gear me-1"></i>Mi Perfil
                </a>
            </div>
        </div>
    </section>

    <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert alert-warning d-flex align-items-center gap-2 mb-4">
        <i class="bi bi-exclamation-triangle-fill"></i>
        <asp:Label ID="lblMensaje" runat="server" />
    </asp:Panel>

    <!-- Tarjetas KPI superiores con iconos y jerarquia clara -->
    <div class="row g-3 mb-4">
        <div class="col-md-4">
            <div class="fm-kpi-card d-flex align-items-center gap-3">
                <span class="fm-kpi-icon icon-primary">
                    <i class="bi bi-bag-check-fill"></i>
                </span>
                <div>
                    <div class="small text-muted text-uppercase fw-semibold">Pedidos realizados</div>
                    <div class="fs-2 fw-bold text-dark lh-sm">
                        <asp:Label ID="lblTotalPedidos" runat="server" Text="0" />
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="fm-kpi-card kpi-emerald d-flex align-items-center gap-3">
                <span class="fm-kpi-icon icon-emerald">
                    <i class="bi bi-cash-coin"></i>
                </span>
                <div>
                    <div class="small text-muted text-uppercase fw-semibold">Total comprado</div>
                    <div class="fs-2 fw-bold text-success lh-sm">
                        $<asp:Label ID="lblTotalComprado" runat="server" Text="0.00" />
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="fm-kpi-card kpi-amber d-flex align-items-center gap-3">
                <span class="fm-kpi-icon icon-amber">
                    <i class="bi bi-calendar-check-fill"></i>
                </span>
                <div>
                    <div class="small text-muted text-uppercase fw-semibold">Última compra</div>
                    <div class="fs-5 fw-bold text-dark mt-1 lh-sm">
                        <asp:Label ID="lblUltimaCompra" runat="server" Text="Sin compras aún" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Lista de facturas del cliente -->
    <div class="fm-card overflow-hidden mb-4">
        <div class="fm-card-header d-flex flex-wrap justify-content-between align-items-center gap-3">
            <span class="d-flex align-items-center gap-2">
                <i class="bi bi-clock-history text-success fs-5"></i>
                <span>Historial de Comprobantes</span>
            </span>
            <div class="input-group input-group-sm" style="max-width: 280px;">
                <span class="input-group-text bg-white"><i class="bi bi-search text-success"></i></span>
                <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar por número..." />
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-fm-primary" OnClick="btnBuscar_Click" />
            </div>
        </div>
        <div class="p-3 p-md-4 table-responsive">
            <asp:GridView ID="gvPedidos" runat="server" AutoGenerateColumns="False" CssClass="table table-hover fm-table align-middle mb-0"
                GridLines="None" OnRowCommand="gvPedidos_RowCommand"
                EmptyDataText="Todavía no tienes compras registradas. Explora el catálogo para realizar tu primer pedido.">
                <EmptyDataRowStyle CssClass="text-center text-muted py-5" />
                <Columns>
                    <asp:TemplateField HeaderText="Comprobante">
                        <ItemTemplate>
                            <span class="fm-invoice-badge">
                                <i class="bi bi-receipt"></i><%# Eval("NumeroFactura") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Fecha">
                        <ItemTemplate>
                            <span class="text-muted small fw-semibold">
                                <i class="bi bi-clock me-1"></i><%# Eval("FechaFactura", "{0:dd/MM/yyyy HH:mm}") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="A nombre de">
                        <ItemTemplate>
                            <span class="fw-semibold text-dark"><%# Eval("Cliente.NombreCliente") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Descuento">
                        <ItemTemplate>
                            <span class="fm-discount-pill">$<%# Eval("Descuento", "{0:N2}") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Total Pagado">
                        <ItemTemplate>
                            <span class="fm-total-pill">$<%# Eval("TotalPagar", "{0:N2}") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end">
                        <ItemTemplate>
                            <div class="d-inline-flex align-items-center gap-2">
                                <asp:Button ID="btnVerDetalle" runat="server" Text="Ver detalle" CommandName="VerDetalle"
                                    CommandArgument='<%# Eval("IDFactura") %>' CssClass="btn btn-sm btn-fm-outline" />
                                <a href='<%# ResolveUrl("~/Facturacion/DescargarComprobante.aspx?id=" + Eval("IDFactura")) %>'
                                   class="btn btn-sm btn-fm-emerald">
                                    <i class="bi bi-file-earmark-pdf-fill me-1"></i>Descargar PDF
                                </a>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- Detalle de productos del pedido seleccionado -->
    <asp:Panel ID="pnlDetallePedido" runat="server" Visible="false" CssClass="fm-card fm-detail-panel overflow-hidden">
        <div class="fm-card-header d-flex flex-wrap justify-content-between align-items-center gap-2">
            <span class="d-flex align-items-center gap-2 flex-wrap">
                <i class="bi bi-list-ul text-success fs-5"></i>
                <span>Detalle del Comprobante</span>
                <span class="fm-invoice-badge">
                    <asp:Label ID="lblNumeroDetalle" runat="server" />
                </span>
            </span>
            <asp:HyperLink ID="hlDescargarDetallePdf" runat="server" CssClass="btn btn-sm btn-fm-primary px-3">
                <i class="bi bi-file-earmark-pdf-fill me-1"></i>Descargar PDF
            </asp:HyperLink>
        </div>
        <div class="p-3 p-md-4 table-responsive">
            <asp:GridView ID="gvDetalles" runat="server" AutoGenerateColumns="False" CssClass="table table-hover fm-table align-middle mb-0" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="Descripcion" HeaderText="Producto" ItemStyle-CssClass="fw-semibold text-dark" />
                    <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" DataFormatString="{0:N0}" ItemStyle-CssClass="fw-bold" />
                    <asp:BoundField DataField="PrecioUnitario" HeaderText="P. Unit." DataFormatString="${0:N2}" ItemStyle-CssClass="text-muted" />
                    <asp:TemplateField HeaderText="Subtotal" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end">
                        <ItemTemplate>
                            <span class="fm-price-tag">$<%# Eval("SubtotalLinea", "{0:N2}") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>
</asp:Content>
