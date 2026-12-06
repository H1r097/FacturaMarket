<%@ Page Title="Mi Carrito y Compra" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Facturacion.aspx.cs" Inherits="ProyectoFacturaMarket_Web.Facturacion.Facturacion" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
        <div>
            <h2 class="fw-bold mb-0"><i class="bi bi-cart4 text-success me-2"></i>Mi Carrito y Facturación</h2>
            <small class="text-muted">Revisa tus productos seleccionados, verifica existencias y completa tu compra.</small>
        </div>
        <div class="d-flex gap-2">
            <a href="~/Default.aspx" runat="server" class="btn btn-fm-outline btn-sm">
                <i class="bi bi-arrow-left me-1"></i>Seguir comprando
            </a>
            <asp:Button ID="btnNuevaFactura" runat="server" Text="Vaciar carrito" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnNuevaFactura_Click" />
        </div>
    </div>

    <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert d-flex align-items-center gap-2 mb-3">
        <asp:Label ID="lblMensaje" runat="server" />
    </asp:Panel>

    <div class="row g-4">
        <!-- Columna izquierda: Datos de Cliente + Catalogo rapido -->
        <div class="col-lg-7">
            <div class="fm-card mb-4">
                <div class="fm-card-header d-flex justify-content-between align-items-center">
                    <span><i class="bi bi-person-vcard text-success me-2"></i>Datos del Cliente</span>
                    <asp:Button ID="btnConsumidorFinal" runat="server" Text="Consumidor Final" CssClass="btn btn-sm btn-outline-success" OnClick="btnConsumidorFinal_Click" />
                </div>
                <div class="p-3">
                    <div class="row g-2 align-items-end">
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

            <!-- Catalogo rapido -->
            <div class="fm-card">
                <div class="fm-card-header d-flex flex-wrap justify-content-between align-items-center gap-2">
                    <span><i class="bi bi-grid-3x3-gap-fill text-success me-2"></i>Agregar más productos</span>
                    <div class="d-flex gap-2 flex-wrap">
                        <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="form-select form-select-sm" style="width:170px;" AutoPostBack="true" OnSelectedIndexChanged="FiltrosCatalogo_Changed" />
                        <div class="input-group input-group-sm" style="width:210px;">
                            <asp:TextBox ID="txtBuscarProducto" runat="server" CssClass="form-control" placeholder="Filtrar producto..." />
                            <asp:Button ID="btnFiltrarCatalogo" runat="server" Text="Ir" CssClass="btn btn-fm-primary" OnClick="FiltrosCatalogo_Changed" />
                        </div>
                    </div>
                </div>
                <div class="p-3">
                    <div class="row g-2 align-items-center mb-3">
                        <div class="col-auto">
                            <label class="small fw-semibold text-muted mb-0">Cantidad a agregar:</label>
                        </div>
                        <div class="col-auto">
                            <asp:TextBox ID="txtCantidadAgregar" runat="server" CssClass="form-control form-control-sm" Text="1" style="width:85px;" />
                        </div>
                    </div>

                    <div class="table-responsive">
                        <asp:GridView ID="gvCatalogo" runat="server" AutoGenerateColumns="False" CssClass="table table-hover fm-table mb-0"
                            GridLines="None" OnRowCommand="gvCatalogo_RowCommand" EmptyDataText="No se encontraron productos disponibles.">
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <img src='<%# ResolveUrl(ObtenerImagen(Eval("NombreProducto").ToString(), Eval("NombreCategoria").ToString())) %>'
                                             alt='<%# Eval("NombreProducto") %>' class="fm-thumb-sm" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="NombreProducto" HeaderText="Producto" />
                                <asp:BoundField DataField="NombreCategoria" HeaderText="Categoría" />
                                <asp:TemplateField HeaderText="Precio">
                                    <ItemTemplate>
                                        <span class="fm-price-tag">$<%# Eval("PrecioVenta", "{0:N2}") %></span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Stock">
                                    <ItemTemplate>
                                        <span class='badge <%# ObtenerClaseBadgeStock(Eval("EstadoStock").ToString()) %>'>
                                            <%# Eval("StockActual", "{0:N0}") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Button ID="btnAgregar" runat="server" Text="+ Agregar" CommandName="AgregarCarrito"
                                            CommandArgument='<%# Eval("IDProducto") %>' CssClass="btn btn-sm btn-fm-emerald"
                                            Enabled='<%# Convert.ToDecimal(Eval("StockActual")) > 0 %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <!-- Columna derecha: Carrito y Checkout -->
        <div class="col-lg-5">
            <div class="fm-checkout-box p-3 p-md-4 mb-4">
                <h5 class="fw-bold mb-3"><i class="bi bi-bag-check-fill text-success me-2"></i>Resumen de Compra</h5>

                <div class="table-responsive mb-3">
                    <asp:GridView ID="gvCarrito" runat="server" AutoGenerateColumns="False" CssClass="table table-sm fm-table mb-0"
                        GridLines="None" OnRowCommand="gvCarrito_RowCommand" EmptyDataText="Tu carrito está vacío. Agrega productos desde el catálogo.">
                        <Columns>
                            <asp:BoundField DataField="Descripcion" HeaderText="Producto" />
                            <asp:BoundField DataField="Cantidad" HeaderText="Cant." DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="PrecioUnitario" HeaderText="P. Unit" DataFormatString="${0:N2}" />
                            <asp:BoundField DataField="SubtotalLinea" HeaderText="Subtotal" DataFormatString="${0:N2}" />
                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkQuitar" runat="server" CommandName="QuitarItem" CommandArgument='<%# Eval("IDProducto") %>'
                                        CssClass="btn btn-sm btn-outline-danger py-0 px-2" ToolTip="Quitar">
                                        <i class="bi bi-trash"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <hr />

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

    <!-- Ultimas facturas emitidas (solo visible para Administrador) -->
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
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>
</asp:Content>
