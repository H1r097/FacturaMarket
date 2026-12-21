using Entidades.Facturacion;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace ProyectoFacturaMarket.Reportes
{
    /// <summary>
    /// Generador de comprobante PDF 1.4 autocontenido (sin paquetes NuGet) con paleta corporativa (#2C3E50, #F2F5F8, #B4BEC8).
    /// </summary>
    public static class FacturaPdfHelper
    {
        private static readonly Encoding WinAnsi = Encoding.GetEncoding(1252);

        public static string GenerarYAbrir(Factura factura, List<DetalleFactura> detalles)
        {
            if (factura == null)
                throw new ArgumentNullException(nameof(factura));

            byte[] pdfBytes = GenerarBytes(factura, detalles ?? factura.Detalles ?? new List<DetalleFactura>());
            string numeroSeguro = (string.IsNullOrWhiteSpace(factura.NumeroFactura) ? "Comprobante" : factura.NumeroFactura)
                .Replace("/", "-")
                .Replace("\\", "-")
                .Replace(":", "-");

            string carpeta = Path.Combine(Path.GetTempPath(), "FacturaMarket_PDF");
            Directory.CreateDirectory(carpeta);

            string rutaArchivo = Path.Combine(carpeta, "Factura_" + numeroSeguro + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf");
            File.WriteAllBytes(rutaArchivo, pdfBytes);

            Process.Start(new ProcessStartInfo
            {
                FileName = rutaArchivo,
                UseShellExecute = true
            });

            return rutaArchivo;
        }

        public static byte[] GenerarBytes(Factura factura, List<DetalleFactura> detalles)
        {
            string numero = string.IsNullOrWhiteSpace(factura.NumeroFactura) ? "SIN-NUMERO" : factura.NumeroFactura;
            string fecha = factura.FechaFactura.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

            string nombreCliente = "Consumidor Final";
            string identificacion = "9999999999999";
            if (factura.Cliente != null)
            {
                string combinado = ((factura.Cliente.NombreCliente ?? string.Empty) + " " + (factura.Cliente.ApellidoCliente ?? string.Empty)).Trim();
                if (!string.IsNullOrWhiteSpace(combinado))
                    nombreCliente = combinado;
                if (!string.IsNullOrWhiteSpace(factura.Cliente.Identificacion))
                    identificacion = factura.Cliente.Identificacion.Trim();
            }

            string vendedor = factura.Usuario != null && !string.IsNullOrWhiteSpace(factura.Usuario.NombreUsuario)
                ? factura.Usuario.NombreUsuario.Trim()
                : "Usuario #" + factura.IdUsuario;

            List<DetalleFactura> items = detalles ?? new List<DetalleFactura>();
            decimal subtotalGeneral = factura.Subtotal0 + factura.Subtotal15;

            StringBuilder content = new StringBuilder();

            // Banda superior corporativa #2C3E50 (RGB 44, 62, 80 -> 0.173 0.243 0.314)
            content.AppendLine("0.173 0.243 0.314 rg");
            content.AppendLine("0 742 595 100 re f");

            // Titulo y numero en blanco
            content.AppendLine("1 1 1 rg");
            AgregarTexto(content, "F2", 18, 42, 796, "FACTURAMARKET");
            AgregarTexto(content, "F1", 10, 42, 774, "Sistema de Gestion y Facturacion para Minimarket");
            AgregarTexto(content, "F2", 12, 375, 796, "COMPROBANTE DE VENTA");
            AgregarTexto(content, "F1", 11, 375, 774, "No. " + numero);

            // Caja datos del cliente (#F2F5F8 = 0.949 0.961 0.973 con borde #B4BEC8 = 0.706 0.745 0.784)
            content.AppendLine("0.949 0.961 0.973 rg");
            content.AppendLine("42 642 511 82 re f");
            content.AppendLine("0.706 0.745 0.784 RG 1 w");
            content.AppendLine("42 642 511 82 re S");

            content.AppendLine("0 0 0 rg");
            AgregarTexto(content, "F2", 9.5f, 54, 706, "DATOS DEL CLIENTE Y EMISION");
            AgregarTexto(content, "F1", 9.5f, 54, 686, "Cliente: " + Recortar(nombreCliente, 44));
            AgregarTexto(content, "F1", 9.5f, 54, 668, "Identificacion / RUC: " + identificacion);
            AgregarTexto(content, "F1", 9.5f, 54, 650, "Atendido por: " + Recortar(vendedor, 40));
            AgregarTexto(content, "F1", 9.5f, 355, 686, "Fecha: " + fecha);
            AgregarTexto(content, "F1", 9.5f, 355, 668, "Comprobante: " + numero);

            // Encabezado de tabla (#2C3E50)
            float y = 608f;
            content.AppendLine("0.173 0.243 0.314 rg");
            content.AppendLine("42 " + Fmt(y - 6f) + " 511 22 re f");
            content.AppendLine("1 1 1 rg");
            AgregarTexto(content, "F2", 9f, 50, y + 2, "PRODUCTO");
            AgregarTexto(content, "F2", 9f, 315, y + 2, "CANT.");
            AgregarTexto(content, "F2", 9f, 370, y + 2, "IVA");
            AgregarTexto(content, "F2", 9f, 415, y + 2, "P. UNIT.");
            AgregarTexto(content, "F2", 9f, 485, y + 2, "SUBTOTAL");

            y -= 24f;
            int maxFilas = 22;
            int contador = 0;

            if (items.Count == 0)
            {
                content.AppendLine("0.502 0.502 0.502 rg");
                AgregarTexto(content, "F1", 9.5f, 50, y, "Sin detalles registrados en este comprobante.");
                y -= 20f;
            }
            else
            {
                foreach (DetalleFactura item in items)
                {
                    if (contador >= maxFilas)
                        break;

                    if (contador % 2 == 1)
                    {
                        content.AppendLine("0.949 0.961 0.973 rg");
                        content.AppendLine("42 " + Fmt(y - 6f) + " 511 20 re f");
                    }

                    string desc = !string.IsNullOrWhiteSpace(item.Descripcion)
                        ? item.Descripcion
                        : (item.Producto != null ? item.Producto.NombreProducto : "Producto");

                    content.AppendLine("0 0 0 rg");
                    AgregarTexto(content, "F1", 9f, 50, y, Recortar(desc, 44));
                    AgregarTexto(content, "F1", 9f, 315, y, item.Cantidad.ToString("N0", CultureInfo.InvariantCulture));
                    AgregarTexto(content, "F1", 9f, 370, y, item.AplicaIva ? "15%" : "0%");
                    AgregarTexto(content, "F1", 9f, 415, y, "$" + item.PrecioUnitario.ToString("N2", CultureInfo.InvariantCulture));
                    AgregarTexto(content, "F1", 9f, 485, y, "$" + item.SubtotalLinea.ToString("N2", CultureInfo.InvariantCulture));

                    content.AppendLine("0.706 0.745 0.784 RG 0.6 w");
                    content.AppendLine("42 " + Fmt(y - 6f) + " m 553 " + Fmt(y - 6f) + " l S");

                    y -= 20f;
                    contador++;
                }
            }

            // Bloque de totales
            float yTotales = Math.Max(165f, y - 18f);
            content.AppendLine("0 0 0 rg");
            AgregarTexto(content, "F1", 9.5f, 355, yTotales, "Subtotal 0%:");
            AgregarTexto(content, "F2", 9.5f, 478, yTotales, "$" + factura.Subtotal0.ToString("N2", CultureInfo.InvariantCulture));

            AgregarTexto(content, "F1", 9.5f, 355, yTotales - 16f, "Subtotal 15%:");
            AgregarTexto(content, "F2", 9.5f, 478, yTotales - 16f, "$" + factura.Subtotal15.ToString("N2", CultureInfo.InvariantCulture));

            AgregarTexto(content, "F1", 9.5f, 355, yTotales - 32f, "Subtotal General:");
            AgregarTexto(content, "F2", 9.5f, 478, yTotales - 32f, "$" + subtotalGeneral.ToString("N2", CultureInfo.InvariantCulture));

            AgregarTexto(content, "F1", 9.5f, 355, yTotales - 48f, "IVA (15%):");
            AgregarTexto(content, "F2", 9.5f, 478, yTotales - 48f, "$" + factura.TotalIva.ToString("N2", CultureInfo.InvariantCulture));

            AgregarTexto(content, "F1", 9.5f, 355, yTotales - 64f, "Descuento:");
            AgregarTexto(content, "F2", 9.5f, 478, yTotales - 64f, "$" + factura.Descuento.ToString("N2", CultureInfo.InvariantCulture));

            // Caja TOTAL (#2C3E50)
            content.AppendLine("0.173 0.243 0.314 rg");
            content.AppendLine("345 " + Fmt(yTotales - 100f) + " 208 26 re f");
            content.AppendLine("1 1 1 rg");
            AgregarTexto(content, "F2", 11f, 355, yTotales - 91f, "TOTAL A PAGAR:");
            AgregarTexto(content, "F2", 11.5f, 475, yTotales - 91f, "$" + factura.TotalPagar.ToString("N2", CultureInfo.InvariantCulture));

            // Pie de pagina (#808080)
            content.AppendLine("0.706 0.745 0.784 RG 0.8 w");
            content.AppendLine("42 58 m 553 58 l S");
            content.AppendLine("0.502 0.502 0.502 rg");
            AgregarTexto(content, "F1", 8.5f, 42, 42, "FacturaMarket - Documento generado desde la aplicacion de escritorio. Gracias por su compra.");

            return ConstruirDocumentoPdf(content.ToString());
        }

        private static byte[] ConstruirDocumentoPdf(string contenidoPagina)
        {
            byte[] streamBytes = WinAnsi.GetBytes(contenidoPagina);

            List<byte[]> objetos = new List<byte[]>
            {
                WinAnsi.GetBytes("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n"),
                WinAnsi.GetBytes("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n"),
                WinAnsi.GetBytes("3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R /F2 5 0 R >> >> /Contents 6 0 R >>\nendobj\n"),
                WinAnsi.GetBytes("4 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>\nendobj\n"),
                WinAnsi.GetBytes("5 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>\nendobj\n")
            };

            using (MemoryStream msObj6 = new MemoryStream())
            {
                byte[] header6 = WinAnsi.GetBytes("6 0 obj\n<< /Length " + streamBytes.Length + " >>\nstream\n");
                byte[] footer6 = WinAnsi.GetBytes("\nendstream\nendobj\n");
                msObj6.Write(header6, 0, header6.Length);
                msObj6.Write(streamBytes, 0, streamBytes.Length);
                msObj6.Write(footer6, 0, footer6.Length);
                objetos.Add(msObj6.ToArray());
            }

            using (MemoryStream pdf = new MemoryStream())
            {
                byte[] cabecera = Encoding.ASCII.GetBytes("%PDF-1.4\n%\xE2\xE3\xCF\xD3\n");
                pdf.Write(cabecera, 0, cabecera.Length);

                List<long> offsets = new List<long> { 0 };
                foreach (byte[] obj in objetos)
                {
                    offsets.Add(pdf.Position);
                    pdf.Write(obj, 0, obj.Length);
                }

                long xrefPos = pdf.Position;
                StringBuilder xref = new StringBuilder();
                xref.AppendLine("xref");
                xref.AppendLine("0 " + (objetos.Count + 1));
                xref.AppendLine("0000000000 65535 f ");
                for (int i = 1; i < offsets.Count; i++)
                {
                    xref.AppendLine(offsets[i].ToString("D10", CultureInfo.InvariantCulture) + " 00000 n ");
                }

                xref.AppendLine("trailer");
                xref.AppendLine("<< /Size " + (objetos.Count + 1) + " /Root 1 0 R >>");
                xref.AppendLine("startxref");
                xref.AppendLine(xrefPos.ToString(CultureInfo.InvariantCulture));
                xref.Append("%%EOF");

                byte[] trailerBytes = Encoding.ASCII.GetBytes(xref.ToString());
                pdf.Write(trailerBytes, 0, trailerBytes.Length);
                return pdf.ToArray();
            }
        }

        private static void AgregarTexto(StringBuilder sb, string fuente, float tamano, float x, float y, string texto)
        {
            sb.AppendLine("BT /" + fuente + " " + Fmt(tamano) + " Tf " + Fmt(x) + " " + Fmt(y) + " Td (" + EscaparPdf(texto) + ") Tj ET");
        }

        private static string EscaparPdf(string texto)
        {
            return (texto ?? string.Empty)
                .Replace("\\", "\\\\")
                .Replace("(", "\\(")
                .Replace(")", "\\)")
                .Replace("\r", " ")
                .Replace("\n", " ");
        }

        private static string Recortar(string texto, int max)
        {
            string limpio = (texto ?? string.Empty).Trim();
            return limpio.Length <= max ? limpio : limpio.Substring(0, max - 3) + "...";
        }

        private static string Fmt(float valor)
        {
            return valor.ToString("0.##", CultureInfo.InvariantCulture);
        }
    }
}

