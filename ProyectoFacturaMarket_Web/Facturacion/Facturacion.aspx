<%@ Page Title="Mi Carrito y Compra" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Facturacion.aspx.cs" Inherits="ProyectoFacturaMarket_Web.Facturacion.Facturacion" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Encabezado moderno de carrito y checkout -->
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-4 gap-3">
        <div class="d-flex align-items-center gap-3">
            <span class="fm-kpi-icon icon-primary">
                <i class="bi bi-cart4"></i>
            </span>
            <div>
                <h2 class="fw-bold mb-0">Mi Carrito y Compra</h2>
                <small class="text-muted">Revisa tus productos, confirma tus datos de facturación y emite tu comprobante al instante.</small>
            </div>
        </div>
        <div class="d-flex gap-2 flex-wrap">
            <a href="~/Default.aspx" runat="server" class="btn btn-fm-outline btn-sm px-3 py-2">
                <i class="bi bi-arrow-left me-1"></i>Seguir comprando
            </a>
            <asp:Button ID="btnNuevaFactura" runat="server" Text="Vaciar carrito" CssClass="btn btn-outline-secondary btn-sm px-3 py-2" OnClick="btnNuevaFactura_Click" />
        </div>
    </div>

    <!-- Mensaje general de alerta o confirmacion -->
    <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert d-flex align-items-center gap-2 mb-4">
        <asp:Label ID="lblMensaje" runat="server" />
    </asp:Panel>

    <!-- Banner destacado con descarga directa del comprobante PDF tras confirmar la compra -->
    <asp:Panel ID="pnlFacturaEmitida" runat="server" Visible="false" CssClass="fm-receipt-banner p-3 p-md-4 mb-4">
        <div class="d-flex flex-wrap justify-content-between align-items-center gap-3">
            <div class="d-flex align-items-center gap-3">
                <span class="badge rounded-circle p-3 bg-success text-white shadow-sm">
                    <i class="bi bi-check-lg fs-5"></i>
                </span>
                <div>
                    <h5 class="fw-bold mb-1 text-success">¡Compra confirmada exitosamente!</h5>
                    <div class="d-flex flex-wrap align-items-center gap-2 text-muted small">
                        <span class="fm-invoice-badge">
                            <i class="bi bi-receipt"></i>
                            <asp:Label ID="lblNumeroEmitido" runat="server" />
                        </span>
                        <span class="fm-discount-pill">
                            Descuento: $<asp:Label ID="lblDescuentoEmitido" runat="server" Text="0.00" />
                        </span>
                        <span class="fm-total-pill">
                            Total pagado: $<asp:Label ID="lblTotalEmitido" runat="server" />
                        </span>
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

    <!-- Layout moderno de 2 columnas en escritorio -->
    <div class="row g-4 align-items-start">
        <!-- Columna izquierda: Lista de productos en carrito -->
        <div class="col-lg-7 col-xl-8">
            <div class="fm-card overflow-hidden">
                <div class="fm-card-header d-flex justify-content-between align-items-center">
                    <span class="d-flex align-items-center gap-2">
                        <i class="bi bi-bag-check-fill text-success fs-5"></i>
                        <span>Productos en tu Carrito</span>
                    </span>
                    <span class="badge rounded-pill bg-success-subtle text-success border border-success-subtle px-3 py-2">
                        <asp:Label ID="lblCantidadLineas" runat="server" Text="0" /> producto(s)
                    </span>
                </div>
                <div class="p-3 p-md-4 table-responsive">
                    <asp:GridView ID="gvCarrito" runat="server" AutoGenerateColumns="False" CssClass="table table-hover fm-table align-middle mb-0"
                        GridLines="None" OnRowCommand="gvCarrito_RowCommand"
                        EmptyDataText="Tu carrito está vacío. Agrega productos desde el catálogo principal.">
                        <EmptyDataRowStyle CssClass="text-center text-muted py-5" />
                        <Columns>
                            <asp:TemplateField HeaderText="Producto">
                                <ItemTemplate>
                                    <div class="d-flex align-items-center gap-3">
                                        <img src='<%# ObtenerImagen(Eval("Producto"), Eval("Descripcion").ToString()) %>'
                                             alt='<%# Eval("Descripcion") %>' class="fm-thumb-sm flex-shrink-0" />
                                        <div>
                                            <div class="fw-bold text-dark"><%# Eval("Descripcion") %></div>
                                            <div class="small text-muted d-md-none">P. Unit.: $<%# Eval("PrecioUnitario", "{0:N2}") %></div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Cantidad">
                                <ItemTemplate>
                                    <div class="fm-qty-stepper">
                                        <asp:LinkButton ID="lnkRestar" runat="server" CommandName="RestarCantidad" CommandArgument='<%# Eval("IDProducto") %>'
                                            CssClass="btn btn-sm btn-outline-secondary fm-qty-btn" ToolTip="Disminuir">&minus;</asp:LinkButton>
                                        <span class="fm-qty-value"><%# Eval("Cantidad", "{0:N0}") %></span>
                                        <asp:LinkButton ID="lnkSumar" runat="server" CommandName="SumarCantidad" CommandArgument='<%# Eval("IDProducto") %>'
                                            CssClass="btn btn-sm btn-outline-success fm-qty-btn" ToolTip="Aumentar">+</asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PrecioUnitario" HeaderText="P. Unit." DataFormatString="${0:N2}" ItemStyle-CssClass="text-muted fw-semibold d-none d-md-table-cell" HeaderStyle-CssClass="d-none d-md-table-cell" />
                            <asp:TemplateField HeaderText="Subtotal">
                                <ItemTemplate>
                                    <span class="fm-price-tag">$<%# Eval("SubtotalLinea", "{0:N2}") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="" ItemStyle-CssClass="text-end">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkQuitar" runat="server" CommandName="QuitarItem" CommandArgument='<%# Eval("IDProducto") %>'
                                        CssClass="fm-btn-remove" ToolTip="Quitar del carrito">
                                        <i class="bi bi-trash3"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- Columna derecha: Tarjeta destacada de Resumen de Compra -->
        <div class="col-lg-5 col-xl-4">
            <div class="fm-checkout-box p-4">
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <h5 class="fw-bold mb-0">
                        <i class="bi bi-receipt-cutoff text-success me-2"></i>Resumen de compra
                    </h5>
                    <span class="badge bg-light text-secondary border">Checkout</span>
                </div>

                <!-- Datos del cliente integrados en el resumen -->
                <div class="fm-checkout-client-box mb-3">
                    <div class="d-flex justify-content-between align-items-center mb-2 gap-2">
                        <span class="fm-checkout-section-title">
                            <i class="bi bi-person-vcard text-success me-1"></i>Datos del cliente
                        </span>
                        <asp:Button ID="btnConsumidorFinal" runat="server" Text="Consumidor Final"
                            CssClass="btn btn-sm btn-outline-success py-0 px-2" OnClick="btnConsumidorFinal_Click" />
                    </div>

                    <div class="mb-2">
                        <label class="form-label small fw-semibold mb-1">Identificación / RUC</label>
                        <div class="input-group input-group-sm">
                            <asp:TextBox ID="txtIdentificacion" runat="server" CssClass="form-control" placeholder="Cédula o RUC" />
                            <asp:Button ID="btnBuscarCliente" runat="server" Text="Buscar" CssClass="btn btn-fm-primary" OnClick="btnBuscarCliente_Click" />
                        </div>
                    </div>

                    <div class="row g-2">
                        <div class="col-6">
                            <label class="form-label small fw-semibold mb-1">Nombres</label>
                            <asp:TextBox ID="txtNombreCliente" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col-6">
                            <label class="form-label small fw-semibold mb-1">Apellidos</label>
                            <asp:TextBox ID="txtApellidoCliente" runat="server" CssClass="form-control form-control-sm" />
                        </div>
                    </div>

                    <div class="d-grid mt-2">
                        <asp:Button ID="btnRegistrarCliente" runat="server" Text="Registrar cliente nuevo"
                            CssClass="btn btn-sm btn-fm-amber" OnClick="btnRegistrarCliente_Click" Visible="false" />
                    </div>
                </div>

                <!-- Descuento por frecuencia mensual -->
                <asp:Panel ID="pnlCheckDescuentoFrecuente" runat="server" Visible="false" CssClass="alert alert-success py-2 px-3 small mb-3 border-success-subtle">
                    <asp:CheckBox ID="chkAplicarDescuentoFrecuente" runat="server" AutoPostBack="true"
                        OnCheckedChanged="chkAplicarDescuentoFrecuente_CheckedChanged"
                        CssClass="fm-check-descuento fw-semibold" />
                </asp:Panel>

                <hr class="fm-divider" />

                <!-- Desglose de totales -->
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <span class="text-muted">Subtotal</span>
                    <strong class="text-dark">$<asp:Label ID="lblSubtotal" runat="server" Text="0.00" /></strong>
                </div>

                <div class="d-flex justify-content-between align-items-center mb-2">
                    <span class="text-muted">IVA</span>
                    <strong class="text-dark">$<asp:Label ID="lblIva" runat="server" Text="0.00" /></strong>
                </div>

                <div class="d-flex justify-content-between align-items-center mb-3">
                    <span class="text-muted">Descuento</span>
                    <strong class="text-success">-$<asp:Label ID="lblDescuento" runat="server" Text="0.00" /></strong>
                </div>

                <div class="fm-total-banner d-flex justify-content-between align-items-center mb-3">
                    <div>
                        <div class="small text-uppercase opacity-75 fw-semibold">Total a pagar</div>
                        <div class="small opacity-75">Impuestos incluidos</div>
                    </div>
                    <span class="fm-total-amount">$<asp:Label ID="lblTotalPagar" runat="server" Text="0.00" /></span>
                </div>

                <asp:Panel ID="pnlRequiereCuenta" runat="server" Visible="false" CssClass="alert alert-light border mb-3 small rounded-3">
                    <div class="fw-semibold mb-2">
                        <i class="bi bi-person-lock text-success me-1"></i>Inicia sesión o crea tu cuenta para emitir tu factura:
                    </div>
                    <div class="d-flex gap-2">
                        <a href="~/Seguridad/Login.aspx?returnUrl=~/Facturacion/Facturacion.aspx" runat="server" class="btn btn-sm btn-fm-primary flex-fill">Iniciar sesión</a>
                        <a href="~/Seguridad/Registro.aspx?returnUrl=~/Facturacion/Facturacion.aspx" runat="server" class="btn btn-sm btn-fm-outline flex-fill">Crear cuenta</a>
                    </div>
                </asp:Panel>

                <div class="d-grid gap-2">
                    <asp:Button ID="btnGuardarFactura" runat="server" Text="Confirmar y Emitir Factura" CssClass="btn btn-fm-primary btn-fm-checkout-cta btn-lg w-100 fw-bold" OnClick="btnGuardarFactura_Click" />
                </div>

                <div class="text-center text-muted small mt-3">
                    <i class="bi bi-shield-check text-success me-1"></i>Comprobante electrónico en PDF al instante
                </div>
            </div>
        </div>
    </div>

    <!-- Historial reciente (solo visible para Administrador) -->
    <asp:Panel ID="pnlFacturasRecientes" runat="server" Visible="false" CssClass="fm-card mt-4 overflow-hidden">
        <div class="fm-card-header d-flex justify-content-between align-items-center">
            <span><i class="bi bi-clock-history text-success me-2"></i>Últimas Facturas Registradas</span>
            <span class="badge bg-light text-secondary border">Solo Administrador</span>
        </div>
        <div class="p-3 p-md-4 table-responsive">
            <asp:GridView ID="gvFacturasRecientes" runat="server" AutoGenerateColumns="False" CssClass="table table-hover fm-table align-middle mb-0"
                GridLines="None" EmptyDataText="Aún no existen facturas registradas.">
                <EmptyDataRowStyle CssClass="text-center text-muted py-4" />
                <Columns>
                    <asp:TemplateField HeaderText="Número">
                        <ItemTemplate>
                            <span class="fm-invoice-badge">
                                <i class="bi bi-receipt"></i><%# Eval("NumeroFactura") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="FechaFactura" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" ItemStyle-CssClass="text-muted small" />
                    <asp:TemplateField HeaderText="Cliente">
                        <ItemTemplate>
                            <span class="fw-semibold text-dark"><%# Eval("Cliente.NombreCliente") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Descuento">
                        <ItemTemplate>
                            <span class="fm-discount-pill">$<%# Eval("Descuento", "{0:N2}") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Total">
                        <ItemTemplate>
                            <span class="fm-total-pill">$<%# Eval("TotalPagar", "{0:N2}") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Comprobante" ItemStyle-CssClass="text-end" HeaderStyle-CssClass="text-end">
                        <ItemTemplate>
                            <a href='<%# ResolveUrl("~/Facturacion/DescargarComprobante.aspx?id=" + Eval("IDFactura")) %>'
                               class="btn btn-sm btn-fm-emerald">
                                <i class="bi bi-file-earmark-pdf-fill me-1"></i>PDF
                            </a>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>
</asp:Content>
