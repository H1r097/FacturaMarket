using Datos;
using Datos.Facturacion;
using Entidades.Facturacion;
using Entidades.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Controlador.Facturacion
{
    public class ResultadoDescuentoFrecuencia
    {
        public int ComprasPreviasEnElMes { get; set; }
        public int NumeroCompraEnElMes { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public decimal MontoDescuento { get; set; }
        public string TextoCheckbox { get; set; }
        public bool AplicaDescuento => PorcentajeDescuento > 0m;
    }

    public class FacturaLN
    {
        public const decimal TarifaIva = 0.15m;
        public const int CompraMinimaTramo1 = 3;
        public const int CompraMinimaTramo2 = 6;
        public const decimal PorcentajeTramo1 = 3m;
        public const decimal PorcentajeTramo2 = 5m;
        private readonly FacturaCD facturaCD = new FacturaCD();

        public string ObtenerSiguienteNumeroFactura()
        {
            try
            {
                return facturaCD.GenerarSiguienteNumeroFactura();
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible generar el número de factura.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al obtener el consecutivo de factura.", ex);
            }
        }

        public bool ValidarStockDisponible(Producto producto, int cantidadEnCarrito, int cantidadAgregar, out int disponible)
        {
            disponible = 0;
            if (producto == null)
                throw new ControladorExcepciones("Seleccione un producto del inventario.");

            if (cantidadAgregar <= 0)
                throw new ControladorExcepciones("La cantidad debe ser mayor que cero.");

            disponible = Math.Max(0, producto.StockActual - cantidadEnCarrito);
            return (cantidadEnCarrito + cantidadAgregar) <= producto.StockActual;
        }

        public Factura CalcularTotales(IEnumerable<DetalleFactura> detalles, decimal descuento = 0m)
        {
            List<DetalleFactura> lista = detalles == null ? new List<DetalleFactura>() : detalles.ToList();

            decimal subtotal0 = Math.Round(
                lista.Where(d => !d.AplicaIva).Sum(d => d.SubtotalLinea),
                2, MidpointRounding.AwayFromZero);

            decimal subtotal15 = Math.Round(
                lista.Where(d => d.AplicaIva).Sum(d => d.SubtotalLinea),
                2, MidpointRounding.AwayFromZero);

            decimal subtotalGeneral = subtotal0 + subtotal15;
            decimal totalIva = Math.Round(subtotal15 * TarifaIva, 2, MidpointRounding.AwayFromZero);
            decimal totalAntesDescuento = subtotalGeneral + totalIva;

            decimal descuentoRedondeado = Math.Round(descuento, 2, MidpointRounding.AwayFromZero);
            if (descuentoRedondeado < 0 || descuentoRedondeado > subtotalGeneral)
                throw new ControladorExcepciones("El descuento debe ser igual o mayor que cero y no puede superar el subtotal de la factura.");

            return new Factura
            {
                Subtotal0 = subtotal0,
                Subtotal15 = subtotal15,
                TotalIva = totalIva,
                Descuento = descuentoRedondeado,
                TotalPagar = totalAntesDescuento - descuentoRedondeado
            };
        }

        public ResultadoDescuentoFrecuencia CalcularDescuentoFrecuenciaMensual(
            Cliente cliente,
            IEnumerable<DetalleFactura> detalles,
            DateTime? fechaReferencia = null)
        {
            ResultadoDescuentoFrecuencia sinDescuento = new ResultadoDescuentoFrecuencia
            {
                ComprasPreviasEnElMes = 0,
                NumeroCompraEnElMes = 0,
                PorcentajeDescuento = 0m,
                MontoDescuento = 0m,
                TextoCheckbox = string.Empty
            };

            if (cliente == null || cliente.IDCliente <= 0)
                return sinDescuento;

            string identificacion = (cliente.Identificacion ?? string.Empty).Trim();
            if (string.Equals(identificacion, ClienteLN.IdentificacionConsumidorFinal, StringComparison.OrdinalIgnoreCase))
                return sinDescuento;

            DateTime fecha = fechaReferencia ?? DateTime.Now;
            List<Factura> facturas = ListarFacturas();
            int comprasPreviasMes = facturas.Count(f =>
                f.IdCliente == cliente.IDCliente &&
                f.FechaFactura.Year == fecha.Year &&
                f.FechaFactura.Month == fecha.Month);

            int numeroCompraActual = comprasPreviasMes + 1;
            decimal porcentaje = 0m;
            if (numeroCompraActual >= CompraMinimaTramo2)
                porcentaje = PorcentajeTramo2;
            else if (numeroCompraActual >= CompraMinimaTramo1)
                porcentaje = PorcentajeTramo1;

            List<DetalleFactura> lista = detalles == null ? new List<DetalleFactura>() : detalles.ToList();
            decimal subtotal0 = Math.Round(
                lista.Where(d => !d.AplicaIva).Sum(d => d.SubtotalLinea),
                2, MidpointRounding.AwayFromZero);
            decimal subtotal15 = Math.Round(
                lista.Where(d => d.AplicaIva).Sum(d => d.SubtotalLinea),
                2, MidpointRounding.AwayFromZero);
            decimal subtotal = subtotal0 + subtotal15;

            decimal montoDescuento = porcentaje > 0m && subtotal > 0m
                ? Math.Round(subtotal * (porcentaje / 100m), 2, MidpointRounding.AwayFromZero)
                : 0m;

            string textoCheckbox = porcentaje > 0m
                ? $"Aplicar descuento de Cliente Frecuente - {porcentaje:0}%"
                : string.Empty;

            return new ResultadoDescuentoFrecuencia
            {
                ComprasPreviasEnElMes = comprasPreviasMes,
                NumeroCompraEnElMes = numeroCompraActual,
                PorcentajeDescuento = porcentaje,
                MontoDescuento = montoDescuento,
                TextoCheckbox = textoCheckbox
            };
        }

        public int RegistrarFactura(Factura factura, List<DetalleFactura> detalles)
        {
            try
            {
                if (factura == null)
                    throw new ControladorExcepciones("Los datos de la factura son obligatorios.");

                if (factura.IdCliente <= 0)
                    throw new ControladorExcepciones("Seleccione o busque un cliente válido antes de facturar.");

                if (factura.IdUsuario <= 0)
                    throw new ControladorExcepciones("No hay un usuario válido en la sesión actual.");

                if (detalles == null || detalles.Count == 0)
                    throw new ControladorExcepciones("Agregue al menos un producto a la factura.");

                foreach (DetalleFactura detalle in detalles)
                {
                    if (detalle == null || detalle.IDProducto <= 0)
                        throw new ControladorExcepciones("Cada línea de detalle debe indicar un producto válido.");
                    if (detalle.Cantidad <= 0)
                        throw new ControladorExcepciones("La cantidad de cada producto debe ser mayor que cero.");
                    if (detalle.PrecioUnitario < 0)
                        throw new ControladorExcepciones("El precio unitario no puede ser negativo.");
                }

                Factura totales = CalcularTotales(detalles, factura.Descuento);
                factura.Subtotal0 = totales.Subtotal0;
                factura.Subtotal15 = totales.Subtotal15;
                factura.TotalIva = totales.TotalIva;
                factura.Descuento = totales.Descuento;
                factura.TotalPagar = totales.TotalPagar;

                if (factura.FechaFactura == DateTime.MinValue)
                    factura.FechaFactura = DateTime.Now;

                return facturaCD.RegistrarFactura(factura, detalles);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                string detalleSql = ex.InnerException != null ? " " + ex.InnerException.Message : string.Empty;
                throw new ControladorExcepciones("No fue posible registrar la factura." + detalleSql, ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al registrar la factura.", ex);
            }
        }

        public List<Factura> ListarFacturas(string filtro = "")
        {
            try
            {
                return facturaCD.ListarFiltro(filtro);
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible consultar las facturas.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al listar las facturas.", ex);
            }
        }

        public List<Factura> ListarFacturasPorCliente(int idUsuario, string identificacion = "", string filtro = "")
        {
            if (idUsuario <= 0)
                throw new ControladorExcepciones("Usuario no válido para consultar el historial de pedidos.");

            string cedulaLimpia = (identificacion ?? string.Empty).Trim();
            List<Factura> todas = ListarFacturas(filtro);

            return todas.Where(f =>
                f.IdUsuario == idUsuario ||
                (!string.IsNullOrWhiteSpace(cedulaLimpia) &&
                 f.Cliente != null &&
                 !string.IsNullOrWhiteSpace(f.Cliente.Identificacion) &&
                 string.Equals(f.Cliente.Identificacion.Trim(), cedulaLimpia, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        public List<DetalleFactura> ListarDetallesPorFactura(int idFactura)
        {
            try
            {
                if (idFactura <= 0)
                    throw new ControladorExcepciones("Seleccione una factura válida para consultar sus detalles.");

                return facturaCD.ListarDetallePorFactura(idFactura);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                throw new ControladorExcepciones("No fue posible consultar los detalles de la factura.", ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al listar los detalles de la factura.", ex);
            }
        }

        public bool EliminarFactura(int idFactura)
        {
            try
            {
                if (idFactura <= 0)
                    throw new ControladorExcepciones("Seleccione una factura válida para eliminar.");

                return facturaCD.EliminarFactura(idFactura);
            }
            catch (ControladorExcepciones)
            {
                throw;
            }
            catch (DatosExcepciones ex)
            {
                string detalleSql = ex.InnerException != null ? " " + ex.InnerException.Message : string.Empty;
                throw new ControladorExcepciones("No fue posible eliminar la factura." + detalleSql, ex);
            }
            catch (Exception ex)
            {
                throw new ControladorExcepciones("Error inesperado al eliminar la factura.", ex);
            }
        }
    }
}

