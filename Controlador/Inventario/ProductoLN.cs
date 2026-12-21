using Datos;
using Datos.Inventario;
using Entidades.ClasesPersonalizadas;
using Entidades.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Controlador.Inventario
{
    public class ProductoLN
    {
        private readonly ProductoCD productoCD = new ProductoCD();

        public List<Producto> ListarProductos(string filtro = "", int idCategoria = 0)
        {
            try
            {
                return productoCD.ListarFiltro(filtro, idCategoria);
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible consultar los productos.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al listar los productos.", ex);
            }
        }

        public List<ProductoVista> ListarProductosVista(string filtro = "", int idCategoria = 0)
        {
            List<Producto> productos = ListarProductos(filtro, idCategoria);
            return productos.Select(p => new ProductoVista
            {
                IDProducto = p.IDProducto,
                IDCategoria = p.IDCategoria,
                NombreProducto = p.NombreProducto,
                NombreCategoria = p.Categoria == null ? string.Empty : p.Categoria.NombreCategoria,
                PrecioCosto = p.PrecioCosto,
                PrecioVenta = p.PrecioVenta,
                StockActual = p.StockActual,
                StockMinimo = p.StockMinimo,
                AplicaIva = p.AplicaIva,
                EstadoStock = ObtenerEstadoStock(p.StockActual, p.StockMinimo),
                ImagenUrl = p.ImagenUrl
            }).ToList();
        }

        public Producto ObtenerPorId(int idProducto)
        {
            try
            {
                if (idProducto <= 0)
                    throw new ControladorExcepciones("El identificador del producto no es válido.");

                return productoCD.ObtenerPorId(idProducto);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible consultar el producto.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al obtener el producto.", ex);
            }
        }

        public static string ObtenerEstadoStock(int stockActual, int stockMinimo)
        {
            if (stockActual <= 0)
                return "AGOTADO";
            if (stockActual <= stockMinimo)
                return "STOCK BAJO";
            return "NORMAL";
        }

        public bool ExisteNombreProducto(string nombre, int idExcluir = 0)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return false;

            string limpio = nombre.Trim();
            List<Producto> productos = ListarProductos();
            return productos.Any(p =>
                p.IDProducto != idExcluir &&
                p.NombreProducto.Trim().Equals(limpio, StringComparison.OrdinalIgnoreCase));
        }

        public int InsertarProducto(Producto producto)
        {
            try
            {
                ValidarProducto(producto, esModificacion: false);
                producto.Estado = true;
                return productoCD.Insertar(producto);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible guardar el producto en la base de datos.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al registrar el producto.", ex);
            }
        }

        public bool ModificarProducto(Producto producto)
        {
            try
            {
                ValidarProducto(producto, esModificacion: true);
                return productoCD.Modificar(producto);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible modificar el producto en la base de datos.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al modificar el producto.", ex);
            }
        }

        public bool DesactivarProducto(int idProducto)
        {
            try
            {
                if (idProducto <= 0)
                    throw new ControladorExcepciones("Seleccione un producto válido para desactivar.");

                return productoCD.Eliminar(idProducto);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible desactivar el producto.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al desactivar el producto.", ex);
            }
        }

        private void ValidarProducto(Producto producto, bool esModificacion)
        {
            if (producto == null)
                throw new ControladorExcepciones("Los datos del producto son obligatorios.");

            if (esModificacion && producto.IDProducto <= 0)
                throw new ControladorExcepciones("Seleccione un producto válido para modificar.");

            if (string.IsNullOrWhiteSpace(producto.NombreProducto))
                throw new ControladorExcepciones("El nombre del producto es obligatorio.");

            if (producto.IDCategoria <= 0)
                throw new ControladorExcepciones("Seleccione una categoría activa.");

            if (producto.PrecioCosto < 0)
                throw new ControladorExcepciones("El precio de costo no puede ser negativo.");

            if (producto.PrecioVenta <= 0)
                throw new ControladorExcepciones("El precio de venta debe ser mayor que cero.");

            if (producto.StockActual < 0)
                throw new ControladorExcepciones("El stock actual no puede ser negativo.");

            if (producto.StockMinimo < 0)
                throw new ControladorExcepciones("El stock mínimo no puede ser negativo.");

            producto.NombreProducto = producto.NombreProducto.Trim();
            producto.ImagenUrl = string.IsNullOrWhiteSpace(producto.ImagenUrl) ? null : producto.ImagenUrl.Trim();
            if (producto.ImagenUrl != null && producto.ImagenUrl.Length > 300)
                throw new ControladorExcepciones("La ruta de la imagen no puede superar los 300 caracteres.");

            int idExcluir = esModificacion ? producto.IDProducto : 0;
            if (ExisteNombreProducto(producto.NombreProducto, idExcluir))
                throw new ControladorExcepciones("Ya existe un producto activo con ese nombre.");
        }
    }
}
