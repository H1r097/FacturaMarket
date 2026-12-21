using Datos.BD;
using Entidades.Facturacion;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;

namespace Datos.Facturacion
{
    public class FacturaCD
    {
        public string GenerarSiguienteNumeroFactura()
        {
            try
            {
                TransactionOptions opciones = new TransactionOptions
                {
                    IsolationLevel = IsolationLevel.ReadCommitted
                };

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, opciones))
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    SP_ObtenerSiguienteNumeroFacturaResult resultado = db.SP_ObtenerSiguienteNumeroFactura().SingleOrDefault();
                    if (resultado == null || string.IsNullOrWhiteSpace(resultado.NumeroFactura))
                        throw new DatosExcepciones("No se pudo generar el consecutivo de factura.");

                    scope.Complete();
                    return resultado.NumeroFactura;
                }
            }
            catch (DatosExcepciones)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al generar el siguiente número de factura.", ex);
            }
        }

        public int RegistrarFactura(Factura factura, List<DetalleFactura> detalles)
        {
            if (factura == null)
                throw new DatosExcepciones("La factura es obligatoria.");
            if (detalles == null || detalles.Count == 0)
                throw new DatosExcepciones("La factura debe contener al menos un detalle.");

            try
            {
                TransactionOptions opciones = new TransactionOptions
                {
                    IsolationLevel = IsolationLevel.ReadCommitted
                };

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, opciones))
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    string numeroFactura = string.IsNullOrWhiteSpace(factura.NumeroFactura)
                        ? db.SP_ObtenerSiguienteNumeroFactura().Single().NumeroFactura
                        : factura.NumeroFactura.Trim();

                    SP_InsertarFacturaResult cabecera = db.SP_InsertarFactura(
                        numeroFactura,
                        factura.FechaFactura,
                        factura.IdCliente,
                        factura.IdUsuario,
                        factura.Subtotal0,
                        factura.Subtotal15,
                        factura.Descuento,
                        factura.TotalIva,
                        factura.TotalPagar
                    ).SingleOrDefault();

                    if (cabecera == null || !cabecera.IDFactura.HasValue)
                        throw new DatosExcepciones("No se pudo obtener el identificador de la factura insertada.");

                    int idFactura = cabecera.IDFactura.Value;

                    foreach (DetalleFactura detalle in detalles)
                    {
                        string descripcion = !string.IsNullOrWhiteSpace(detalle.Descripcion)
                            ? detalle.Descripcion.Trim()
                            : (detalle.Producto != null ? detalle.Producto.NombreProducto.Trim() : string.Empty);

                        db.SP_DescontarStockProducto(detalle.IDProducto, detalle.Cantidad);

                        SP_InsertarDetalleFacturaResult detalleRes = db.SP_InsertarDetalleFactura(
                            idFactura,
                            detalle.IDProducto,
                            descripcion,
                            detalle.Cantidad,
                            detalle.PrecioUnitario,
                            detalle.AplicaIva
                        ).SingleOrDefault();

                        detalle.IDFactura = idFactura;
                        if (detalleRes != null && detalleRes.IDDetalleFactura.HasValue)
                            detalle.IDDetalleFactura = detalleRes.IDDetalleFactura.Value;
                    }

                    scope.Complete();

                    factura.IDFactura = idFactura;
                    factura.NumeroFactura = numeroFactura;
                    factura.Detalles = detalles;

                    return idFactura;
                }
            }
            catch (DatosExcepciones)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al registrar la factura de forma transaccional.", ex);
            }
        }

        public List<Factura> ListarFiltro(string filtro = "")
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.ObjectTrackingEnabled = false;
                    return db.SP_ListarFacturaFiltro(string.IsNullOrWhiteSpace(filtro) ? null : filtro.Trim())
                        .Select(f => new Factura(
                            f.IDFactura,
                            f.NumeroFactura,
                            f.FechaFactura,
                            f.IdCliente,
                            new Cliente
                            {
                                IDCliente = f.IdCliente,
                                Identificacion = f.Identificacion,
                                NombreCliente = f.NombreCompletoCliente
                            },
                            f.IdUsuario,
                            new Usuario
                            {
                                IDUsuario = f.IdUsuario,
                                NombreUsuario = f.NombreUsuario
                            },
                            f.Subtotal0,
                            f.Subtotal15,
                            f.Descuento,
                            f.TotalIva,
                            f.TotalPagar))
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar las facturas.", ex);
            }
        }

        public List<DetalleFactura> ListarDetallePorFactura(int idFactura)
        {
            try
            {
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.ObjectTrackingEnabled = false;
                    return db.SP_ListarDetallePorFactura(idFactura)
                        .Select(d => new DetalleFactura
                        {
                            IDDetalleFactura = d.IDDetalleFactura,
                            IDFactura = d.IDFactura,
                            IDProducto = d.IDProducto,
                            Descripcion = d.Descripcion,
                            Cantidad = d.Cantidad,
                            PrecioUnitario = d.PrecioUnitario,
                            AplicaIva = d.AplicaIva
                        })
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al listar los detalles de la factura.", ex);
            }
        }

        public bool EliminarFactura(int idFactura)
        {
            if (idFactura <= 0)
                throw new DatosExcepciones("El identificador de la factura no es válido.");

            try
            {
                TransactionOptions opciones = new TransactionOptions
                {
                    IsolationLevel = IsolationLevel.ReadCommitted
                };

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, opciones))
                using (MinisuperDBDataContext db = MinisuperDBDataContext.Crear())
                {
                    db.SP_EliminarFactura(idFactura);
                    scope.Complete();
                    return true;
                }
            }
            catch (DatosExcepciones)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new DatosExcepciones("Error al eliminar la factura y restaurar el inventario.", ex);
            }
        }
    }
}
