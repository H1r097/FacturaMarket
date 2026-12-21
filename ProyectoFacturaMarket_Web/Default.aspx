<%@ Page Title="Catálogo de Productos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ProyectoFacturaMarket_Web.Default" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Banner principal tipo supermercado online -->
    <section class="fm-hero-banner mb-4">
        <div class="row align-items-center g-3">
            <div class="col-lg-8">
                <span class="fm-hero-badge mb-2"><i class="bi bi-stars me-1"></i>Precios bajos todos los días</span>
                <h1 class="fw-bold mb-2">Bienvenido a FacturaMarket</h1>
                <p class="mb-0 opacity-90">
                    Explora nuestros productos de abarrotes, bebidas y limpieza con stock actualizado en tiempo real. Agrega al carrito y finaliza tu compra en segundos.
                </p>
            </div>
            <div class="col-lg-4 text-lg-end">
                <a href="~/Facturacion/Facturacion.aspx" runat="server" class="btn btn-fm-amber btn-lg px-4">
                    <i class="bi bi-cart-check-fill me-2"></i>Ver mi carrito
                </a>
            </div>
        </div>
    </section>

    <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert d-flex align-items-center justify-content-between gap-2 mb-4">
        <asp:Label ID="lblMensaje" runat="server" />
        <a href="~/Facturacion/Facturacion.aspx" runat="server" class="btn btn-sm btn-fm-primary">Ir al carrito</a>
    </asp:Panel>

    <!-- Barra de filtros y categorias -->
    <div class="fm-card p-3 mb-4">
        <div class="row g-3 align-items-center">
            <div class="col-md-5">
                <div class="input-group">
                    <span class="input-group-text bg-white"><i class="bi bi-search text-success"></i></span>
                    <asp:TextBox ID="txtFiltroNombre" runat="server" CssClass="form-control" placeholder="Buscar por nombre de producto..." />
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="btn btn-fm-primary" OnClick="Filtros_Changed" />
                </div>
            </div>
            <div class="col-md-4">
                <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Filtros_Changed" />
            </div>
            <div class="col-md-3 text-md-end">
                <span class="text-muted small fw-semibold">
                    Mostrando <asp:Label ID="lblTotalCatalogo" runat="server" Text="0" /> productos
                </span>
            </div>
        </div>
    </div>

    <!-- Grilla de tarjetas de productos -->
    <asp:Panel ID="pnlVacio" runat="server" Visible="false" CssClass="fm-card p-5 text-center">
        <i class="bi bi-basket text-muted" style="font-size: 2.5rem;"></i>
        <h5 class="fw-bold mt-3 mb-1">No encontramos productos</h5>
        <p class="text-muted mb-3">Prueba con otro término de búsqueda o selecciona todas las categorías.</p>
        <asp:Button ID="btnVerTodos" runat="server" Text="Ver todo el catálogo" CssClass="btn btn-fm-primary" OnClick="btnVerTodos_Click" />
    </asp:Panel>

    <div class="row g-4">
        <asp:Repeater ID="rptProductos" runat="server" OnItemCommand="rptProductos_ItemCommand">
            <ItemTemplate>
                <div class="col-12 col-sm-6 col-md-4 col-lg-3">
                    <article class="fm-product-card">
                        <div class="fm-product-img-wrap">
                            <span class="fm-product-cat-pill">
                                <i class="bi bi-tag-fill me-1 opacity-75"></i><%# Eval("NombreCategoria") %>
                            </span>
                            <img src='<%# ObtenerImagen(Eval("ImagenUrl") as string, Eval("NombreProducto").ToString(), Eval("NombreCategoria").ToString()) %>'
                                 alt='<%# Eval("NombreProducto") %>'
                                 class="fm-product-img" />
                        </div>
                        <div class="fm-product-body">
                            <h3 class="fm-product-title"><%# Eval("NombreProducto") %></h3>

                            <div class="fm-product-price-row">
                                <span class="fm-product-price">
                                    <span class="fm-product-price-currency">$</span><%# Eval("PrecioVenta", "{0:N2}") %>
                                </span>
                                <span class='badge fm-stock-badge <%# ObtenerClaseBadgeStock(Eval("EstadoStock").ToString()) %>'>
                                    <%# ObtenerTextoStock(Eval("EstadoStock").ToString(), Convert.ToInt32(Eval("StockActual"))) %>
                                </span>
                            </div>

                            <div class="fm-product-actions">
                                <div class="fm-qty-row">
                                    <span class="fm-qty-label">
                                        <i class="bi bi-hash me-1"></i>Cantidad
                                    </span>
                                    <asp:TextBox ID="txtCantidad" runat="server" CssClass="form-control form-control-sm fm-qty-input" TextMode="Number" min="1" step="1" Text="1" />
                                </div>
                                <div class="d-grid">
                                    <asp:Button ID="btnAgregarCarrito" runat="server"
                                        Text="Agregar al carrito"
                                        CommandName="Agregar"
                                        CommandArgument='<%# Eval("IDProducto") %>'
                                        CssClass="btn btn-fm-primary btn-fm-add w-100 fw-bold"
                                        Enabled='<%# Convert.ToInt32(Eval("StockActual")) > 0 %>' />
                                </div>
                            </div>
                        </div>
                    </article>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
