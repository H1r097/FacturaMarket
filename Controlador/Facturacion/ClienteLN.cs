using Datos;
using Datos.Facturacion;
using Entidades.Facturacion;
using System;
using System.Collections.Generic;

namespace Controlador.Facturacion
{
    public class ClienteLN
    {
        public const string IdentificacionConsumidorFinal = "9999999999999";
        private readonly ClienteCD clienteCD = new ClienteCD();

        public List<Cliente> ListarClientes(string filtro = "")
        {
            try
            {
                return clienteCD.ListarFiltro(filtro);
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible consultar los clientes.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al listar los clientes.", ex);
            }
        }

        public Cliente ObtenerConsumidorFinal()
        {
            try
            {
                return clienteCD.ObtenerConsumidorFinal();
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible obtener el cliente Consumidor Final.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al cargar Consumidor Final.", ex);
            }
        }

        public Cliente BuscarPorIdentificacion(string identificacion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(identificacion))
                    throw new ControladorExcepciones("Ingrese la identificación del cliente.");

                return clienteCD.BuscarPorIdentificacion(identificacion.Trim());
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible buscar el cliente.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al buscar el cliente.", ex);
            }
        }

        public int RegistrarCliente(Cliente cliente)
        {
            try
            {
                ValidarCliente(cliente, esModificacion: false);

                Cliente existente = clienteCD.BuscarPorIdentificacion(cliente.Identificacion);
                if (existente != null)
                    throw new ControladorExcepciones("Ya existe un cliente registrado con esa identificación.");

                return clienteCD.Insertar(cliente);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible registrar el cliente en la base de datos.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al registrar el cliente.", ex);
            }
        }

        public bool ModificarCliente(Cliente cliente)
        {
            try
            {
                ValidarCliente(cliente, esModificacion: true);

                Cliente existente = clienteCD.BuscarPorIdentificacion(cliente.Identificacion);
                if (existente != null && existente.IDCliente != cliente.IDCliente)
                    throw new ControladorExcepciones("Ya existe otro cliente con esa identificación.");

                return clienteCD.Modificar(cliente);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible modificar el cliente en la base de datos.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al modificar el cliente.", ex);
            }
        }

        public bool EliminarCliente(int idCliente)
        {
            try
            {
                if (idCliente <= 0)
                    throw new ControladorExcepciones("Seleccione un cliente válido para eliminar.");

                Cliente consumidorFinal = clienteCD.BuscarPorIdentificacion(IdentificacionConsumidorFinal);
                if (consumidorFinal != null && consumidorFinal.IDCliente == idCliente)
                    throw new ControladorExcepciones("No se puede eliminar el registro de Consumidor Final.");

                return clienteCD.Eliminar(idCliente);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible eliminar el cliente. Verifique que no tenga facturas asociadas.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al eliminar el cliente.", ex);
            }
        }

        private static void ValidarCliente(Cliente cliente, bool esModificacion)
        {
            if (cliente == null)
                throw new ControladorExcepciones("Los datos del cliente son obligatorios.");

            if (esModificacion && cliente.IDCliente <= 0)
                throw new ControladorExcepciones("Seleccione un cliente válido para modificar.");

            if (string.IsNullOrWhiteSpace(cliente.Identificacion))
                throw new ControladorExcepciones("La identificación del cliente es obligatoria.");

            if (string.IsNullOrWhiteSpace(cliente.TipoIdentificacion))
                throw new ControladorExcepciones("El tipo de identificación es obligatorio.");

            if (string.IsNullOrWhiteSpace(cliente.NombreCliente))
                throw new ControladorExcepciones("El nombre del cliente es obligatorio.");

            if (string.IsNullOrWhiteSpace(cliente.ApellidoCliente))
                throw new ControladorExcepciones("El apellido del cliente es obligatorio.");

            cliente.Identificacion = cliente.Identificacion.Trim();
            cliente.TipoIdentificacion = cliente.TipoIdentificacion.Trim();
            cliente.NombreCliente = cliente.NombreCliente.Trim();
            cliente.ApellidoCliente = cliente.ApellidoCliente.Trim();
            cliente.Direccion = (cliente.Direccion ?? string.Empty).Trim();
            cliente.Telefono = (cliente.Telefono ?? string.Empty).Trim();
        }
    }
}
