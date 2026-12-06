using Datos.BD;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Datos.Seguridad
{
    public class UsuarioCD
    {
        public Usuario ValidarLogin(string username, string contrasena)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.ObjectTrackingEnabled = false;
                    SP_ValidarLoginResult u = db.SP_ValidarLogin(username.Trim(), contrasena.Trim())
                        .SingleOrDefault();

                    if (u == null)
                        return null;

                    return new Usuario(
                        u.IDUsuario,
                        u.NombreUsuario,
                        u.Cedula,
                        u.Username,
                        u.Contrasena,
                        u.Rol,
                        u.Estado);
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al validar las credenciales del usuario.", ex);
            }
        }

        public List<Usuario> ListarFiltro(string filtro = "")
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.ObjectTrackingEnabled = false;
                    return db.SP_ListarUsuarioFiltro(string.IsNullOrWhiteSpace(filtro) ? null : filtro.Trim())
                        .Select(u => new Usuario(
                            u.IDUsuario,
                            u.NombreUsuario,
                            u.Cedula,
                            u.Username,
                            string.Empty,
                            u.Rol,
                            u.Estado))
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar los usuarios.", ex);
            }
        }

        public int Insertar(Usuario usuario)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    SP_InsertarUsuarioResult resultado = db.SP_InsertarUsuario(
                        usuario.NombreUsuario.Trim(),
                        usuario.Cedula.Trim(),
                        usuario.Username.Trim(),
                        usuario.Contrasena,
                        usuario.Rol.Trim(),
                        usuario.Estado
                    ).SingleOrDefault();

                    int idGenerado = resultado != null && resultado.IDUsuario.HasValue
                        ? resultado.IDUsuario.Value
                        : 0;
                    usuario.IDUsuario = idGenerado;
                    return idGenerado;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar el usuario.", ex);
            }
        }

        public bool Modificar(Usuario usuario)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.SP_ModificarUsuario(
                        usuario.IDUsuario,
                        usuario.NombreUsuario.Trim(),
                        usuario.Cedula.Trim(),
                        usuario.Username.Trim(),
                        usuario.Contrasena,
                        usuario.Rol.Trim(),
                        usuario.Estado
                    );
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al modificar el usuario.", ex);
            }
        }

        public bool Eliminar(int idUsuario)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.SP_EliminarUsuario(idUsuario);
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al desactivar el usuario.", ex);
            }
        }
    }
}
