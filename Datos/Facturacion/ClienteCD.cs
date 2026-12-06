using Datos.BD;
using Entidades.Facturacion;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Datos.Facturacion
{
    public class ClienteCD
    {
        public List<Cliente> ListarFiltro(string filtro = "")
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.ObjectTrackingEnabled = false;
                    return db.SP_ListarClienteFiltro(string.IsNullOrWhiteSpace(filtro) ? null : filtro.Trim())
                        .Select(c => new Cliente(
                            c.IDCliente,
                            c.Identificacion,
                            c.TipoIdentificacion,
                            c.NombreCliente,
                            c.ApellidoCliente,
                            c.Direccion,
                            c.Telefono))
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar los clientes.", ex);
            }
        }

        public Cliente BuscarPorIdentificacion(string identificacion)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.ObjectTrackingEnabled = false;
                    SP_BuscarClientePorIdentificacionResult c = db.SP_BuscarClientePorIdentificacion(identificacion.Trim())
                        .SingleOrDefault();

                    if (c == null)
                        return null;

                    return new Cliente(
                        c.IDCliente,
                        c.Identificacion,
                        c.TipoIdentificacion,
                        c.NombreCliente,
                        c.ApellidoCliente,
                        c.Direccion,
                        c.Telefono);
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al buscar cliente por identificación.", ex);
            }
        }

        public Cliente ObtenerConsumidorFinal()
        {
            const string identificacion = "9999999999999";
            Cliente cliente = BuscarPorIdentificacion(identificacion);
            if (cliente != null)
                return cliente;

            Cliente consumidorFinal = new Cliente
            {
                Identificacion = identificacion,
                TipoIdentificacion = "Consumidor final",
                NombreCliente = "Consumidor",
                ApellidoCliente = "Final",
                Direccion = string.Empty,
                Telefono = string.Empty
            };

            consumidorFinal.IDCliente = Insertar(consumidorFinal);
            return BuscarPorIdentificacion(identificacion) ?? consumidorFinal;
        }

        public int Insertar(Cliente cliente)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    SP_InsertarClienteResult resultado = db.SP_InsertarCliente(
                        cliente.Identificacion.Trim(),
                        cliente.TipoIdentificacion.Trim(),
                        cliente.NombreCliente.Trim(),
                        cliente.ApellidoCliente.Trim(),
                        cliente.Direccion ?? string.Empty,
                        cliente.Telefono ?? string.Empty
                    ).SingleOrDefault();

                    int idGenerado = resultado != null && resultado.IDCliente.HasValue
                        ? resultado.IDCliente.Value
                        : 0;
                    cliente.IDCliente = idGenerado;
                    return idGenerado;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al insertar el cliente.", ex);
            }
        }

        public bool Modificar(Cliente cliente)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.SP_ModificarCliente(
                        cliente.IDCliente,
                        cliente.Identificacion.Trim(),
                        cliente.TipoIdentificacion.Trim(),
                        cliente.NombreCliente.Trim(),
                        cliente.ApellidoCliente.Trim(),
                        cliente.Direccion ?? string.Empty,
                        cliente.Telefono ?? string.Empty
                    );
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al modificar el cliente.", ex);
            }
        }

        public bool Eliminar(int idCliente)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.SP_EliminarCliente(idCliente);
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar el cliente.", ex);
            }
        }
    }
}
