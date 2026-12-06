<%@ Page Title="Mi Carrito y Compra" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Facturacion.aspx.cs" Inherits="ProyectoFacturaMarket_Web.Facturacion.Facturacion" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
        <div>
            <h2 class="fw-bold mb-0"><i class="bi bi-cart4 text-success me-2"></i>Mi Carrito y Compra</h2>
            <small class="text-muted">Confirma tus datos, ajusta cantidades y emite tu comprobante en segundos.</small>
        </div>
        <div class="d-flex gap-2">
            <a href="~/Default.aspx" runat="server" class="btn btn-fm-outline btn-sm">
                <i class="bi bi-arrow-left me-1"></i>Seguir comprando
            </a>
            <asp:Button ID="btnNuevaFactura" runat="server" Text="Vaciar carrito" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnNuevaFactura_Click" />
        </div>
    </div>

    <!-- Mensaje general de alerta o confirmacion -->
    <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert d-flex align-items-center gap-2 mb-3">
        <asp:Label ID="lblMensaje" runat="server" />
    </asp:Panel>

    <!-- Banner destacado con descarga directa del comprobante PDF tras confirmar la compra -->
    <asp:Panel ID="pnlFacturaEmitida" runat="server" Visible="false" CssClass="fm-card p-3 p-md-4 mb-4 border-success">
        <div class="d-flex flex-wrap justify-content-between align-items-center gap-3">
            <div class="d-flex align-items-center gap-3">
                <span class="badge rounded-circle p-3 bg-success text-white">
                    <i class="bi bi-check-lg fs-5"></i>
                </span>
                <div>
                    <h5 class="fw-bold mb-1 text-success">¡Compra confirmada exitosamente!</h5>
                    <div class="text-muted small">
                        Comprobante <strong><asp:Label ID="lblNumeroEmitido" runat="server" /></strong>
                        &middot; Descuento: <strong>$<asp:Label ID="lblDescuentoEmitido" runat="server" Text="0.00" /></strong>
                        &middot; Total pagado: <strong>$<asp:Label ID="lblTotalEmitido" runat="server" /></strong>
                    </div>
                </div>
            </div>
            <div class="d-flex gap-2 flex-wrap">
                <asp:HyperLink ID="hlDescargarPdf" runat="server" NavigateUrl="~/Facturacion/DescargarComprobante.aspx"
                    CssClass="btn btn-fm-primary px-4">
                    <i class="bi bi-file-earmark-pdf-fill me-2"></i>Descargar Comprobante (PDF)
                </asp:HyperLink>
                <a href="~/Default.aspx" runat="server" class="btn btn-fm-outline">Volver a la tienda</a>
            </div>
        </div>
    </asp:Panel>

    <!-- Diseno limpio en 2 columnas -->
    <div class="row g-4 align-items-start">
        <!-- Columna izquierda (mas ancha): Datos del Cliente + Resumen de Compra -->
        <div class="col-lg-8">
            <!-- Tarjeta 1: Datos del Cliente -->
            <div class="fm-card mb-4">
                <div class="fm-card-header d-flex flex-wrap justify-content-between align-items-center gap-2">
                    <span><i class="bi bi-person-vcard text-success me-2"></i>Datos del Cliente</span>
                    <asp:Button ID="btnConsumidorFinal" runat="server" Text="Consumidor Final" CssClass="btn btn-sm btn-outline-success" OnClick="btnConsumidorFinal_Click" />
                </div>
                <div class="p-3 p-md-4">
                    <div class="row g-3 align-items-end">
                        <div class="col-md-4">
                            <label class="form-label small fw-semibold">Identificación / RUC</label>
                            <div class="input-group input-group-sm">
                                <asp:TextBox ID="txtIdentificacion" runat="server" CssClass="form-control" placeholder="Cédula o RUC" />
                                <asp:Button ID="btnBuscarCliente" runat="server" Text="Buscar" CssClass="btn btn-fm-primary" OnClick="btnBuscarCliente_Click" />
                            </div>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label small fw-semibold">Nombres</label>
                            <asp:TextBox ID="txtNombreCliente" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label small fw-semibold">Apellidos</label>
                            <asp:TextBox ID="txtApellidoCliente" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-md-2 d-grid">
                            <asp:Button ID="btnRegistrarCliente" runat="server" Text="Registrar" CssClass="btn btn-sm btn-fm-amber" OnClick="btnRegistrarCliente_Click" Visible="false" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- Tarjeta 2: Resumen de Compra (productos seleccionados) -->
            <div class="fm-card">
                <div class="fm-card-header d-flex justify-content-between align-items-center">
                    <span><i class="bi bi-bag-check-fill text-success me-2"></i>Resumen de Compra</span>
                    <span class="small text-muted"><asp:Label ID="lblCantidadLineas" runat="server" Text="0" /> producto(s)</span>
                </div>
                <div class="p-3 table-responsive">
                    <asp:GridView ID="gvCarrito" runat="server" AutoGenerateColumns="False" CssClass="table table-hover fm-table mb-0"
                        GridLines="None" OnRowCommand="gvCarrito_RowCommand"
                        EmptyDataText="Tu carrito está vacío. Agrega productos desde el catálogo principal.">
                        <Columns>
                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <img src='<%# ResolveUrl(ObtenerImagen(Eval("Descripcion").ToString())) %>'
                                         alt='<%# Eval("Descripcion") %>' class="fm-thumb-sm" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Descripcion" HeaderText="Producto" />
                            <asp:TemplateField HeaderText="Cantidad">
                                <ItemTemplate>
                                    <div class="d-inline-flex align-items-center gap-1">
                                        <asp:LinkButton ID="lnkRestar" runat="server" CommandName="RestarCantidad" CommandArgument='<%# Eval("IDProducto") %>'
                                            CssClass="btn btn-sm btn-outline-secondary py-0 px-2" ToolTip="Disminuir">-</asp:LinkButton>
                                        <span class="fw-semibold px-2"><%# Eval("Cantidad", "{0:N2}") %></span>
                                        <asp:LinkButton ID="lnkSumar" runat="server" CommandName="SumarCantidad" CommandArgument='<%# Eval("IDProducto") %>'
                                            CssClass="btn btn-sm btn-outline-success py-0 px-2" ToolTip="Aumentar">+</asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PrecioUnitario" HeaderText="P. Unit." DataFormatString="${0:N2}" />
                            <asp:TemplateField HeaderText="Subtotal">
                                <ItemTemplate>
                                    <span class="fm-price-tag">$<%# Eval("SubtotalLinea", "{0:N2}") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkQuitar" runat="server" CommandName="QuitarItem" CommandArgument='<%# Eval("IDProducto") %>'
                                        CssClass="btn btn-sm btn-outline-danger py-0 px-2" ToolTip="Quitar del carrito">
                                        <i class="bi bi-trash"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- Columna derecha: Tarjeta de pago -->
        <div class="col-lg-4">
            <div class="fm-checkout-box p-4">
                <h5 class="fw-bold mb-3"><i class="bi bi-credit-card-2-front-fill text-success me-2"></i>Detalle de Pago</h5>

                <asp:Panel ID="pnlCheckDescuentoFrecuente" runat="server" Visible="false" CssClass="alert alert-success py-2 px-3 small mb-3">
                    <div class="d-flex align-items-center gap-2">
                        <i class="bi bi-patch-check-fill"></i>
                        <asp:CheckBox ID="chkAplicarDescuentoFrecuente" runat="server" AutoPostBack="true"
                            OnCheckedChanged="chkAplicarDescuentoFrecuente_CheckedChanged"
                            CssClass="fw-semibold mb-0" />
                    </div>
                </asp:Panel>

                <div class="d-flex justify-content-between mb-2">
                    <span class="text-muted">Subtotal:</span>
                    <strong>$<asp:Label ID="lblSubtotal" runat="server" Text="0.00" /></strong>
                </div>

                <div class="d-flex justify-content-between align-items-center mb-3">
                    <span class="text-muted">Descuento ($):</span>
                    <div class="input-group input-group-sm" style="width:140px;">
                        <asp:TextBox ID="txtDescuento" runat="server" CssClass="form-control text-end" Text="0.00" />
                        <asp:Button ID="btnAplicarDescuento" runat="server" Text="OK" CssClass="btn btn-outline-secondary" OnClick="btnAplicarDescuento_Click" />
                    </div>
                </div>

                <div class="fm-total-banner d-flex justify-content-between align-items-center mb-3">
                    <span class="fw-semibold">TOTAL A PAGAR</span>
                    <span class="fm-total-amount">$<asp:Label ID="lblTotalPagar" runat="server" Text="0.00" /></span>
                </div>

                <asp:Panel ID="pnlRequiereCuenta" runat="server" Visible="false" CssClass="alert alert-light border mb-3 small">
                    <div class="fw-semibold mb-2"><i class="bi bi-person-lock text-success me-1"></i>Inicia sesión o crea tu cuenta para emitir tu factura:</div>
                    <div class="d-flex gap-2">
                        <a href="~/Seguridad/Login.aspx?returnUrl=~/Facturacion/Facturacion.aspx" runat="server" class="btn btn-sm btn-fm-primary flex-fill">Iniciar sesión</a>
                        <a href="~/Seguridad/Registro.aspx?returnUrl=~/Facturacion/Facturacion.aspx" runat="server" class="btn btn-sm btn-fm-outline flex-fill">Crear cuenta</a>
                    </div>
                </asp:Panel>

                <div class="d-grid gap-2">
                    <asp:Button ID="btnGuardarFactura" runat="server" Text="Confirmar y Emitir Factura" CssClass="btn btn-fm-amber btn-lg" OnClick="btnGuardarFactura_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Historial reciente (solo visible para Administrador) -->
    <asp:Panel ID="pnlFacturasRecientes" runat="server" Visible="false" CssClass="fm-card mt-4">
        <div class="fm-card-header">
            <i class="bi bi-clock-history text-success me-2"></i>Últimas Facturas Registradas
        </div>
        <div class="p-3 table-responsive">
            <asp:GridView ID="gvFacturasRecientes" runat="server" AutoGenerateColumns="False" CssClass="table table-hover fm-table mb-0"
                GridLines="None" EmptyDataText="Aún no existen facturas registradas.">
                <Columns>
                    <asp:BoundField DataField="NumeroFactura" HeaderText="Número" />
                    <asp:BoundField DataField="FechaFactura" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:TemplateField HeaderText="Cliente">
                        <ItemTemplate><%# Eval("Cliente.NombreCliente") %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Descuento" HeaderText="Descuento" DataFormatString="${0:N2}" />
                    <asp:BoundField DataField="TotalPagar" HeaderText="Total" DataFormatString="${0:N2}" />
                    <asp:TemplateField HeaderText="Comprobante">
                        <ItemTemplate>
                            <a href='<%# ResolveUrl("~/Facturacion/DescargarComprobante.aspx?id=" + Eval("IDFactura")) %>'
                               class="btn btn-sm btn-outline-success">
                                <i class="bi bi-file-earmark-pdf me-1"></i>PDF
                            </a>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>
</asp:Content>
