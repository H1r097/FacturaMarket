using System;

namespace ProyectoFacturaMarket_Web.Inventario
{
    /// <summary>
    /// Resuelve la imagen local del producto dentro de Content/img/productos/ con respaldo por defecto.
    /// </summary>
    public static class CatalogoImagenes
    {
        private const string BaseRuta = "~/Content/img/productos/";
        private const string ImagenDefecto = BaseRuta + "default-producto.jpg";

        public static string ObtenerRuta(string nombreProducto, string nombreCategoria = "")
        {
            string nombre = (nombreProducto ?? string.Empty).ToLowerInvariant();
            string categoria = (nombreCategoria ?? string.Empty).ToLowerInvariant();

            if (nombre.Contains("arroz"))
                return BaseRuta + "arroz.jpg";
            if (nombre.Contains("aceite"))
                return BaseRuta + "aceite.jpg";
            if (nombre.Contains("coca") || nombre.Contains("cola") || nombre.Contains("gaseosa"))
                return BaseRuta + "coca-cola.jpg";
            if (nombre.Contains("agua"))
                return BaseRuta + "agua.jpg";
            if (nombre.Contains("detergente") || nombre.Contains("jabon") || nombre.Contains("jabón"))
                return BaseRuta + "detergente.jpg";
            if (nombre.Contains("pino") || nombre.Contains("desinfect") || nombre.Contains("cloro") || nombre.Contains("limpia"))
                return BaseRuta + "desinfectante.jpg";

            if (categoria.Contains("bebida"))
                return BaseRuta + "agua.jpg";
            if (categoria.Contains("limpieza") || categoria.Contains("aseo"))
                return BaseRuta + "detergente.jpg";
            if (categoria.Contains("abarrote") || categoria.Contains("vívere") || categoria.Contains("vivere"))
                return BaseRuta + "arroz.jpg";

            return ImagenDefecto;
        }
    }
}

