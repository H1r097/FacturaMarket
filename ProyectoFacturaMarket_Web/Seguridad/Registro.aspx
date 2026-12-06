<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Registro.aspx.cs" Inherits="ProyectoFacturaMarket_Web.Seguridad.Registro" %>
<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Crear Cuenta de Cliente - FacturaMarket</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="~/Content/site.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="formRegistro" runat="server">
        <div class="fm-login-wrapper">
            <div class="fm-login-card row g-0">
                <div class="col-md-5 fm-login-hero d-flex flex-column justify-content-between">
                    <div>
                        <span class="badge bg-warning text-dark px-3 py-2 rounded-pill fw-bold mb-4">
                            <i class="bi bi-person-plus-fill me-1"></i>Nuevo Cliente
                        </span>
                        <h2 class="fw-bold mb-3">Crea tu cuenta en FacturaMarket</h2>
                        <p class="opacity-75 mb-4">
                            Regístrate en segundos con rol de Cliente para comprar tus productos favoritos y agilizar tu facturación.
                        </p>
                    </div>
                    <div class="small opacity-75">
                        <div class="mb-2"><i class="bi bi-shield-check text-warning me-2"></i>Tus datos se guardan de forma segura</div>
                        <div><i class="bi bi-bag-heart-fill text-warning me-2"></i>Acceso inmediato al carrito y compras</div>
                    </div>
                </div>

                <div class="col-md-7 p-4 p-md-5 bg-white">
                    <div class="d-flex justify-content-between align-items-center mb-3">
                        <div>
                            <h3 class="fw-bold mb-1">Registro de Cliente</h3>
                            <p class="text-muted small mb-0">Completa tus datos personales para crear tu cuenta.</p>
                        </div>
                        <a href="~/Default.aspx" runat="server" class="btn btn-sm btn-outline-secondary">
                            <i class="bi bi-arrow-left me-1"></i>Tienda
                        </a>
                    </div>

                    <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert alert-danger mb-3">
                        <asp:Label ID="lblMensaje" runat="server" />
                    </asp:Panel>

                    <div class="row g-3">
                        <div class="col-sm-6">
                            <label class="form-label small fw-semibold">Nombres</label>
                            <asp:TextBox ID="txtNombres" runat="server" CssClass="form-control" placeholder="Ej. María José" MaxLength="75" />
                        </div>
                        <div class="col-sm-6">
                            <label class="form-label small fw-semibold">Apellidos</label>
                            <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control" placeholder="Ej. Pérez López" MaxLength="75" />
                        </div>
                        <div class="col-sm-6">
                            <label class="form-label small fw-semibold">Cédula o RUC</label>
                            <asp:TextBox ID="txtCedula" runat="server" CssClass="form-control" placeholder="Ej. 0701234567" MaxLength="20" />
                        </div>
                        <div class="col-sm-6">
                            <label class="form-label small fw-semibold">Teléfono (opcional)</label>
                            <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" placeholder="Ej. 0991234567" MaxLength="30" />
                        </div>
                        <div class="col-12">
                            <label class="form-label small fw-semibold">Dirección (opcional)</label>
                            <asp:TextBox ID="txtDireccion" runat="server" CssClass="form-control" placeholder="Ej. Av. Rocafuerte y 25 de Junio" MaxLength="250" />
                        </div>
                        <div class="col-12">
                            <label class="form-label small fw-semibold">Usuario de acceso</label>
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Ej. maria.perez" MaxLength="50" />
                        </div>
                        <div class="col-sm-6">
                            <label class="form-label small fw-semibold">Contraseña</label>
                            <asp:TextBox ID="txtContrasena" runat="server" TextMode="Password" CssClass="form-control" placeholder="Mínimo 4 caracteres" />
                        </div>
                        <div class="col-sm-6">
                            <label class="form-label small fw-semibold">Confirmar contraseña</label>
                            <asp:TextBox ID="txtConfirmar" runat="server" TextMode="Password" CssClass="form-control" placeholder="Repite la contraseña" />
                        </div>
                    </div>

                    <div class="d-grid mt-4 mb-3">
                        <asp:Button ID="btnRegistrar" runat="server" Text="Crear mi cuenta" CssClass="btn btn-fm-primary btn-lg" OnClick="btnRegistrar_Click" />
                    </div>

                    <div class="text-center border-top pt-3">
                        <span class="text-muted small">¿Ya tienes una cuenta?</span>
                        <a href="~/Seguridad/Login.aspx" runat="server" class="fw-semibold text-decoration-none ms-1" style="color: #0F766E;">
                            Iniciar sesión
                        </a>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>

