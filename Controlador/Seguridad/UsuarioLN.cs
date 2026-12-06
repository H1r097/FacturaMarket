using Datos;
using Datos.Seguridad;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Controlador.Seguridad
{
    public class UsuarioLN
    {
        private readonly UsuarioCD usuarioCD = new UsuarioCD();

        public Usuario ValidarLogin(string username, string contrasena)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(contrasena))
                    throw new ControladorExcepciones("Ingrese su usuario y contraseña.");

                return usuarioCD.ValidarLogin(username.Trim(), contrasena.Trim());
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible validar las credenciales con la base de datos.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al iniciar sesión.", ex);
            }
        }

        public List<Usuario> ListarUsuarios(string filtro = "")
        {
            try
            {
                return usuarioCD.ListarFiltro(filtro);
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible consultar los usuarios.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al listar los usuarios.", ex);
            }
        }

        public int RegistrarUsuario(Usuario usuario)
        {
            try
            {
                ValidarUsuario(usuario, esModificacion: false);

                List<Usuario> existentes = usuarioCD.ListarFiltro();
                if (existentes.Any(u => u.Username.Equals(usuario.Username, StringComparison.OrdinalIgnoreCase)))
                    throw new ControladorExcepciones("El nombre de usuario (username) ya está registrado.");
                if (existentes.Any(u => u.Cedula.Equals(usuario.Cedula, StringComparison.OrdinalIgnoreCase)))
                    throw new ControladorExcepciones("Ya existe un usuario registrado con esa cédula.");

                usuario.Estado = true;
                return usuarioCD.Insertar(usuario);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible registrar el usuario en la base de datos.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al registrar el usuario.", ex);
            }
        }

        public bool ModificarUsuario(Usuario usuario)
        {
            try
            {
                ValidarUsuario(usuario, esModificacion: true);

                List<Usuario> existentes = usuarioCD.ListarFiltro();
                if (existentes.Any(u => u.IDUsuario != usuario.IDUsuario && u.Username.Equals(usuario.Username, StringComparison.OrdinalIgnoreCase)))
                    throw new ControladorExcepciones("Otro usuario ya utiliza ese nombre de usuario.");
                if (existentes.Any(u => u.IDUsuario != usuario.IDUsuario && u.Cedula.Equals(usuario.Cedula, StringComparison.OrdinalIgnoreCase)))
                    throw new ControladorExcepciones("Otro usuario ya tiene registrada esa cédula.");

                return usuarioCD.Modificar(usuario);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible modificar el usuario en la base de datos.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al modificar el usuario.", ex);
            }
        }

        public bool DesactivarUsuario(int idUsuario)
        {
            try
            {
                if (idUsuario <= 0)
                    throw new ControladorExcepciones("Seleccione un usuario válido para desactivar.");

                return usuarioCD.Eliminar(idUsuario);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible desactivar el usuario.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al desactivar el usuario.", ex);
            }
        }

        private static void ValidarUsuario(Usuario usuario, bool esModificacion)
        {
            if (usuario == null)
                throw new ControladorExcepciones("Los datos del usuario son obligatorios.");

            if (esModificacion && usuario.IDUsuario <= 0)
                throw new ControladorExcepciones("Seleccione un usuario válido para modificar.");

            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                throw new ControladorExcepciones("El nombre completo del usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.Cedula))
                throw new ControladorExcepciones("La cédula del usuario es obligatoria.");

            if (string.IsNullOrWhiteSpace(usuario.Username))
                throw new ControladorExcepciones("El nombre de usuario (username) es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.Contrasena))
                throw new ControladorExcepciones("La contraseña es obligatoria.");

            if (string.IsNullOrWhiteSpace(usuario.Rol))
                throw new ControladorExcepciones("El rol del usuario es obligatorio.");

            usuario.NombreUsuario = usuario.NombreUsuario.Trim();
            usuario.Cedula = usuario.Cedula.Trim();
            usuario.Username = usuario.Username.Trim();
            usuario.Rol = usuario.Rol.Trim();
        }
    }
}
