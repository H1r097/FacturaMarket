<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ProyectoFacturaMarket_Web.Seguridad.Login" %>
<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Iniciar Sesión - FacturaMarket</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="~/Content/site.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="formLogin" runat="server">
        <div class="fm-login-wrapper">
            <div class="fm-login-card row g-0">
                <div class="col-md-5 fm-login-hero d-flex flex-column justify-content-between">
                    <div>
                        <div class="d-inline-flex align-items-center gap-2 mb-4">
                            <span class="badge bg-warning text-dark px-3 py-2 rounded-pill fw-bold">
                                <i class="bi bi-basket2-fill me-1"></i>FacturaMarket
                            </span>
                        </div>
                        <h2 class="fw-bold mb-3">Gestión ágil para tu Minimarket</h2>
                        <p class="opacity-75 mb-4">
                            Controla tu punto de venta, desglose tributario (0% y 15% IVA) e inventario en tiempo real desde la web.
                        </p>
                    </div>
                    <div class="small opacity-75">
                        <div class="mb-2"><i class="bi bi-check-circle-fill text-warning me-2"></i>Facturación transaccional con descuento automático de stock</div>
                        <div class="mb-2"><i class="bi bi-check-circle-fill text-warning me-2"></i>Alertas visuales de stock bajo y agotado</div>
                        <div><i class="bi bi-check-circle-fill text-warning me-2"></i>Acceso seguro basado en roles</div>
                    </div>
                </div>
                <div class="col-md-7 p-4 p-md-5 bg-white">
                    <div class="mb-4">
                        <h3 class="fw-bold mb-1">Bienvenido</h3>
                        <p class="text-muted mb-0">Ingresa tus credenciales para acceder al sistema.</p>
                    </div>

                    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger d-flex align-items-center gap-2" role="alert">
                        <i class="bi bi-exclamation-triangle-fill"></i>
                        <asp:Label ID="lblError" runat="server" />
                    </asp:Panel>

                    <div class="mb-3">
                        <label for="txtUsuario" class="form-label fw-semibold">Usuario</label>
                        <div class="input-group">
                            <span class="input-group-text bg-light"><i class="bi bi-person"></i></span>
                            <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" placeholder="Ej. admin" />
                        </div>
                    </div>

                    <div class="mb-4">
                        <label for="txtClave" class="form-label fw-semibold">Contraseña</label>
                        <div class="input-group">
                            <span class="input-group-text bg-light"><i class="bi bi-lock"></i></span>
                            <asp:TextBox ID="txtClave" runat="server" TextMode="Password" CssClass="form-control" placeholder="Ingrese su contraseña" />
                        </div>
                    </div>

                    <div class="d-grid gap-2">
                        <asp:Button ID="btnIngresar" runat="server" Text="Ingresar al Sistema" CssClass="btn btn-fm-primary btn-lg" OnClick="btnIngresar_Click" />
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
