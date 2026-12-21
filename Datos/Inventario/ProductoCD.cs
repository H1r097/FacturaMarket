using Datos.BD;
using Entidades.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Datos.Inventario
{
    public class ProductoCD
    {
        public List<Producto> ListarFiltro(string filtro = "", int idCategoria = 0)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.ObjectTrackingEnabled = false;
                    return db.SP_ListarProductoFiltro(
                            string.IsNullOrWhiteSpace(filtro) ? null : filtro.Trim(),
                            idCategoria)
                        .Select(p => new Producto(
                            p.IDProducto,
                            p.NombreProducto,
                            p.IDCategoria,
                            new Categoria(p.IDCategoria, p.NombreCategoria, true),
                            p.PrecioCosto,
                            p.PrecioVenta,
                            p.StockMinimo,
                            p.StockActual,
                            p.AplicaIva,
                            p.Estado,
                            p.ImagenUrl))
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar los productos.", ex);
            }
        }

        public Producto ObtenerPorId(int idProducto)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.ObjectTrackingEnabled = false;
                    SP_ObtenerProductoPorIdResult p = db.SP_ObtenerProductoPorId(idProducto).SingleOrDefault();
                    if (p == null)
                        return null;

                    return new Producto(
                        p.IDProducto,
                        p.NombreProducto,
                        p.IDCategoria,
                        new Categoria(p.IDCategoria, p.NombreCategoria, true),
                        p.PrecioCosto,
                        p.PrecioVenta,
                        p.StockMinimo,
                        p.StockActual,
                        p.AplicaIva,
                        p.Estado,
                        p.ImagenUrl);
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al consultar el producto por ID.", ex);
            }
        }

        public int Insertar(Producto producto)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    SP_InsertarProductoResult resultado = db.SP_InsertarProducto(
                        producto.NombreProducto.Trim(),
                        producto.IDCategoria,
                        producto.PrecioCosto,
                        producto.PrecioVenta,
                        producto.StockActual,
                        producto.StockMinimo,
                        producto.AplicaIva,
                        producto.Estado,
                        string.IsNullOrWhiteSpace(producto.ImagenUrl) ? null : producto.ImagenUrl.Trim()
                    ).SingleOrDefault();

                    int idGenerado = resultado != null && resultado.IDProducto.HasValue
                        ? resultado.IDProducto.Value
                        : 0;
                    producto.IDProducto = idGenerado;
                    return idGenerado;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar el producto.", ex);
            }
        }

        public bool Modificar(Producto producto)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.SP_ModificarProducto(
                        producto.IDProducto,
                        producto.NombreProducto.Trim(),
                        producto.IDCategoria,
                        producto.PrecioCosto,
                        producto.PrecioVenta,
                        producto.StockActual,
                        producto.StockMinimo,
                        producto.AplicaIva,
                        producto.Estado,
                        string.IsNullOrWhiteSpace(producto.ImagenUrl) ? null : producto.ImagenUrl.Trim()
                    );
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al modificar el producto.", ex);
            }
        }

        public bool Eliminar(int idProducto)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.SP_EliminarProducto(idProducto);
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al desactivar el producto.", ex);
            }
        }
    }
}
