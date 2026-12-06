<%@ Page Title="Mi Perfil y Mis Datos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MiPerfil.aspx.cs" Inherits="ProyectoFacturaMarket_Web.Seguridad.MiPerfil" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">
        <div>
            <h2 class="fw-bold mb-0"><i class="bi bi-person-circle text-success me-2"></i>Mi Perfil / Mis Datos</h2>
            <small class="text-muted">Actualiza tu información de facturación y mantén segura tu contraseña.</small>
        </div>
        <div class="d-flex gap-2">
            <asp:HyperLink ID="hlMisPedidos" runat="server" NavigateUrl="~/Facturacion/MisPedidos.aspx" CssClass="btn btn-fm-amber btn-sm" Visible="false">
                <i class="bi bi-receipt-cutoff me-1"></i>Mis Pedidos
            </asp:HyperLink>
            <a href="~/Default.aspx" runat="server" class="btn btn-fm-outline btn-sm">
                <i class="bi bi-arrow-left me-1"></i>Volver al catálogo
            </a>
        </div>
    </div>

    <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert mb-4">
        <asp:Label ID="lblMensaje" runat="server" />
    </asp:Panel>

    <div class="row g-4">
        <!-- Datos de facturacion y cuenta -->
        <div class="col-lg-7">
            <div class="fm-card p-4">
                <h5 class="fw-bold mb-3"><i class="bi bi-person-vcard-fill text-success me-2"></i>Datos Personales y de Facturación</h5>

                <div class="row g-3">
                    <div class="col-md-6">
                        <label class="form-label small fw-semibold">Identificación / RUC</label>
                        <asp:TextBox ID="txtIdentificacion" runat="server" CssClass="form-control" MaxLength="20" />
                    </div>
                    <div class="col-md-6">
                        <label class="form-label small fw-semibold">Tipo de Identificación</label>
                        <asp:DropDownList ID="ddlTipoIdentificacion" runat="server" CssClass="form-select">
                            <asp:ListItem Text="Cédula" Value="Cédula" />
                            <asp:ListItem Text="RUC" Value="RUC" />
                            <asp:ListItem Text="Pasaporte" Value="Pasaporte" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-6">
                        <label class="form-label small fw-semibold">Nombres</label>
                        <asp:TextBox ID="txtNombres" runat="server" CssClass="form-control" MaxLength="100" />
                    </div>
                    <div class="col-md-6">
                        <label class="form-label small fw-semibold">Apellidos</label>
                        <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control" MaxLength="100" />
                    </div>
                    <div class="col-md-6">
                        <label class="form-label small fw-semibold">Teléfono</label>
                        <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" MaxLength="30" />
                    </div>
                    <div class="col-md-6">
                        <label class="form-label small fw-semibold">Usuario de acceso</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" MaxLength="50" />
                    </div>
                    <div class="col-12">
                        <label class="form-label small fw-semibold">Dirección</label>
                        <asp:TextBox ID="txtDireccion" runat="server" CssClass="form-control" MaxLength="250" />
                    </div>
                </div>

                <div class="d-flex justify-content-end mt-4">
                    <asp:Button ID="btnGuardarDatos" runat="server" Text="Guardar cambios" CssClass="btn btn-fm-primary px-4" OnClick="btnGuardarDatos_Click" />
                </div>
            </div>
        </div>

        <!-- Cambio de contrasena -->
        <div class="col-lg-5">
            <div class="fm-card p-4">
                <h5 class="fw-bold mb-3"><i class="bi bi-shield-lock-fill text-warning me-2"></i>Seguridad y Contraseña</h5>
                <p class="text-muted small mb-3">Ingresa tu contraseña actual y define una nueva clave de acceso.</p>

                <div class="mb-3">
                    <label class="form-label small fw-semibold">Contraseña actual</label>
                    <asp:TextBox ID="txtClaveActual" runat="server" TextMode="Password" CssClass="form-control" placeholder="Tu contraseña actual" />
                </div>
                <div class="mb-3">
                    <label class="form-label small fw-semibold">Nueva contraseña</label>
                    <asp:TextBox ID="txtClaveNueva" runat="server" TextMode="Password" CssClass="form-control" placeholder="Mínimo 4 caracteres" />
                </div>
                <div class="mb-4">
                    <label class="form-label small fw-semibold">Confirmar nueva contraseña</label>
                    <asp:TextBox ID="txtClaveConfirmar" runat="server" TextMode="Password" CssClass="form-control" placeholder="Repite la nueva contraseña" />
                </div>

                <div class="d-grid">
                    <asp:Button ID="btnCambiarClave" runat="server" Text="Actualizar contraseña" CssClass="btn btn-fm-amber" OnClick="btnCambiarClave_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

