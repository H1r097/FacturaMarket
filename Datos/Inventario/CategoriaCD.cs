using Datos.BD;
using Entidades.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Datos.Inventario
{
    public class CategoriaCD
    {
        public List<Categoria> ListarFiltro(string filtro = "")
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.ObjectTrackingEnabled = false;
                    return db.SP_ListarCategoriaFiltro(string.IsNullOrWhiteSpace(filtro) ? null : filtro.Trim())
                        .Select(c => new Categoria(c.IDCategoria, c.NombreCategoria, c.Estado))
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar las categorías.", ex);
            }
        }

        public int Insertar(Categoria categoria)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    SP_InsertarCategoriaResult resultado = db.SP_InsertarCategoria(
                        categoria.NombreCategoria.Trim(),
                        categoria.Estado
                    ).SingleOrDefault();

                    int idGenerado = resultado != null && resultado.IDCategoria.HasValue
                        ? resultado.IDCategoria.Value
                        : 0;
                    categoria.IDCategoria = idGenerado;
                    return idGenerado;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar la categoría.", ex);
            }
        }

        public bool Modificar(Categoria categoria)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.SP_ModificarCategoria(
                        categoria.IDCategoria,
                        categoria.NombreCategoria.Trim(),
                        categoria.Estado
                    );
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al modificar la categoría.", ex);
            }
        }

        public bool Eliminar(int idCategoria)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.SP_EliminarCategoria(idCategoria);
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al desactivar la categoría.", ex);
            }
        }
    }
}
