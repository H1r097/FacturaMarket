using Entidades.Facturacion;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace ProyectoFacturaMarket_Web.Facturacion
{
    /// <summary>
    /// Genera un archivo PDF 1.4 valido y autocontenido (sin dependencias externas) para el comprobante de compra.
    /// </summary>
    public static class GeneradorComprobantePdf
    {
        private static readonly Encoding WinAnsi = Encoding.GetEncoding(1252);

        public static byte[] Generar(Factura factura)
        {
            if (factura == null)
                throw new ArgumentNullException(nameof(factura));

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

            List<DetalleFactura> detalles = factura.Detalles ?? new List<DetalleFactura>();
            decimal subtotalGeneral = factura.Subtotal0 + factura.Subtotal15;

            StringBuilder content = new StringBuilder();

            // Encabezado verde esmeralda (#0F766E)
            content.AppendLine("0.059 0.463 0.431 rg");
            content.AppendLine("0 742 595 100 re f");

            // Franja acento ambar (#F59E0B)
            content.AppendLine("0.961 0.620 0.043 rg");
            content.AppendLine("0 737 595 5 re f");

            // Titulo en blanco
            content.AppendLine("1 1 1 rg");
            AgregarTexto(content, "F2", 22, 42, 795, "FacturaMarket");
            AgregarTexto(content, "F1", 10, 42, 775, "Minimarket en linea | Comprobante de Compra");
            AgregarTexto(content, "F2", 12, 385, 795, "COMPROBANTE");
            AgregarTexto(content, "F1", 11, 385, 777, "No. " + numero);

            // Caja datos del cliente (#F8FAFC con borde #CBD5E1)
            content.AppendLine("0.973 0.980 0.988 rg");
            content.AppendLine("42 645 511 75 re f");
            content.AppendLine("0.80 0.84 0.88 RG 0.8 w");
            content.AppendLine("42 645 511 75 re S");

            content.AppendLine("0.118 0.161 0.231 rg");
            AgregarTexto(content, "F2", 10, 54, 702, "DATOS DEL CLIENTE");
            AgregarTexto(content, "F1", 10, 54, 684, "Cliente: " + Recortar(nombreCliente, 50));
            AgregarTexto(content, "F1", 10, 54, 666, "Identificacion / RUC: " + identificacion);
            AgregarTexto(content, "F1", 10, 360, 684, "Fecha de emision: " + fecha);
            AgregarTexto(content, "F1", 10, 360, 666, "Comprobante: " + numero);

            // Cabecera tabla de productos
            float y = 612f;
            content.AppendLine("0.945 0.961 0.976 rg");
            content.AppendLine("42 " + Fmt(y - 6f) + " 511 22 re f");
            content.AppendLine("0.118 0.161 0.231 rg");
            AgregarTexto(content, "F2", 9.5f, 50, y + 2, "PRODUCTO");
            AgregarTexto(content, "F2", 9.5f, 330, y + 2, "CANT.");
            AgregarTexto(content, "F2", 9.5f, 400, y + 2, "P. UNIT.");
            AgregarTexto(content, "F2", 9.5f, 480, y + 2, "SUBTOTAL");

            y -= 24f;
            int maxFilas = 22;
            int contador = 0;

            foreach (DetalleFactura item in detalles)
            {
                if (contador >= maxFilas)
                    break;

                string desc = !string.IsNullOrWhiteSpace(item.Descripcion)
                    ? item.Descripcion
                    : (item.Producto != null ? item.Producto.NombreProducto : "Producto");

                content.AppendLine("0.118 0.161 0.231 rg");
                AgregarTexto(content, "F1", 9.5f, 50, y, Recortar(desc, 48));
                AgregarTexto(content, "F1", 9.5f, 330, y, item.Cantidad.ToString("N2", CultureInfo.InvariantCulture));
                AgregarTexto(content, "F1", 9.5f, 400, y, "$" + item.PrecioUnitario.ToString("N2", CultureInfo.InvariantCulture));
                AgregarTexto(content, "F1", 9.5f, 480, y, "$" + item.SubtotalLinea.ToString("N2", CultureInfo.InvariantCulture));

                // Linea divisoria suave
                content.AppendLine("0.89 0.91 0.94 RG 0.5 w");
                content.AppendLine("42 " + Fmt(y - 6f) + " m 553 " + Fmt(y - 6f) + " l S");

                y -= 20f;
                contador++;
            }

            // Bloque de totales (Subtotal, IVA sin porcentaje, Descuento y Total Pagado)
            float yTotales = Math.Max(160f, y - 16f);
            content.AppendLine("0.118 0.161 0.231 rg");
            AgregarTexto(content, "F1", 10.5f, 355, yTotales, "Subtotal:");
            AgregarTexto(content, "F2", 10.5f, 475, yTotales, "$" + subtotalGeneral.ToString("N2", CultureInfo.InvariantCulture));

            AgregarTexto(content, "F1", 10.5f, 355, yTotales - 18f, "IVA:");
            AgregarTexto(content, "F2", 10.5f, 475, yTotales - 18f, "$" + factura.TotalIva.ToString("N2", CultureInfo.InvariantCulture));

            AgregarTexto(content, "F1", 10.5f, 355, yTotales - 36f, "Descuento:");
            AgregarTexto(content, "F2", 10.5f, 475, yTotales - 36f, "$" + factura.Descuento.ToString("N2", CultureInfo.InvariantCulture));

            // Barra destacada TOTAL PAGADO
            content.AppendLine("0.059 0.463 0.431 rg");
            content.AppendLine("345 " + Fmt(yTotales - 72f) + " 208 28 re f");
            content.AppendLine("1 1 1 rg");
            AgregarTexto(content, "F2", 11.5f, 355, yTotales - 62f, "TOTAL PAGADO:");
            content.AppendLine("0.992 0.902 0.541 rg");
            AgregarTexto(content, "F2", 12.5f, 475, yTotales - 62f, "$" + factura.TotalPagar.ToString("N2", CultureInfo.InvariantCulture));

            // Pie de pagina
            content.AppendLine("0.85 0.88 0.91 RG 0.6 w");
            content.AppendLine("42 62 m 553 62 l S");
            content.AppendLine("0.39 0.45 0.54 rg");
            AgregarTexto(content, "F1", 8.5f, 42, 46, "Gracias por su compra en FacturaMarket. Conserve este comprobante para cualquier consulta.");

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

