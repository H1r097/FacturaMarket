using Datos;
using Datos.Inventario;
using Entidades.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Controlador.Inventario
{
    public class CategoriaLN
    {
        private readonly CategoriaCD categoriaCD = new CategoriaCD();

        public List<Categoria> ListarCategorias(string filtro = "")
        {
            try
            {
                return categoriaCD.ListarFiltro(filtro);
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible consultar las categorías.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al listar las categorías.", ex);
            }
        }

        public bool ExisteNombreCategoria(string nombre, int idExcluir = 0)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return false;

            string limpio = nombre.Trim();
            List<Categoria> categorias = ListarCategorias();
            return categorias.Any(c =>
                c.IDCategoria != idExcluir &&
                c.NombreCategoria.Trim().Equals(limpio, StringComparison.OrdinalIgnoreCase));
        }

        public int InsertarCategoria(Categoria categoria)
        {
            try
            {
                if (categoria == null)
                    throw new ControladorExcepciones("Los datos de la categoría son obligatorios.");

                if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
                    throw new ControladorExcepciones("El nombre de la categoría es obligatorio.");

                categoria.NombreCategoria = categoria.NombreCategoria.Trim();

                if (ExisteNombreCategoria(categoria.NombreCategoria))
                    throw new ControladorExcepciones("Ya existe una categoría activa con ese nombre.");

                categoria.Estado = true;
                return categoriaCD.Insertar(categoria);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible guardar la categoría en la base de datos.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al registrar la categoría.", ex);
            }
        }

        public bool ModificarCategoria(Categoria categoria)
        {
            try
            {
                if (categoria == null || categoria.IDCategoria <= 0)
                    throw new ControladorExcepciones("Seleccione una categoría válida para modificar.");

                if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
                    throw new ControladorExcepciones("El nombre de la categoría es obligatorio.");

                categoria.NombreCategoria = categoria.NombreCategoria.Trim();

                if (ExisteNombreCategoria(categoria.NombreCategoria, categoria.IDCategoria))
                    throw new ControladorExcepciones("Ya existe otra categoría activa con ese nombre.");

                return categoriaCD.Modificar(categoria);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible modificar la categoría en la base de datos.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al modificar la categoría.", ex);
            }
        }

        public bool DesactivarCategoria(int idCategoria)
        {
            try
            {
                if (idCategoria <= 0)
                    throw new ControladorExcepciones("Seleccione una categoría válida para desactivar.");

                return categoriaCD.Eliminar(idCategoria);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible desactivar la categoría.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al desactivar la categoría.", ex);
            }
        }
    }
}
