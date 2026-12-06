using Entidades.Seguridad;
using System;
using System.Web;

namespace ProyectoFacturaMarket_Web.Seguridad
{
    /// <summary>
    /// Acceso seguro a la sesión HTTP del usuario autenticado (aislado por sesión, nunca estado estático compartido).
    /// </summary>
    public static class SesionWeb
    {
        private const string ClaveUsuario = "UsuarioSesion";

        public static Usuario UsuarioActual
        {
            get
            {
                HttpContext ctx = HttpContext.Current;
                if (ctx == null || ctx.Session == null)
                    return null;
                return ctx.Session[ClaveUsuario] as Usuario;
            }
            set
            {
                HttpContext ctx = HttpContext.Current;
                if (ctx != null && ctx.Session != null)
                    ctx.Session[ClaveUsuario] = value;
            }
        }

        public static bool EstaAutenticado => UsuarioActual != null;

        public static bool EsAdmin =>
            UsuarioActual != null &&
            !string.IsNullOrWhiteSpace(UsuarioActual.Rol) &&
            UsuarioActual.Rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase);

        public static bool EsCliente =>
            UsuarioActual != null &&
            !string.IsNullOrWhiteSpace(UsuarioActual.Rol) &&
            UsuarioActual.Rol.Equals("Cliente", StringComparison.OrdinalIgnoreCase);

        public static void CerrarSesion()
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx != null && ctx.Session != null)
            {
                ctx.Session.Clear();
                ctx.Session.Abandon();
            }
        }
    }
}
