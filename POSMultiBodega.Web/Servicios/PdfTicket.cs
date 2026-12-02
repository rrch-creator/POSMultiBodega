using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.Web.Servicios
{
    // Ticket PDF básico autogenerado sin ejecutables externos ni licencias de terceros.
    public static class PdfTicket
    {
        static string Limpiar(string s) => new string ((s ?? "").Select(c => c >= 32 && c <= 126 ? c : ' ').ToArray()).Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
        public static byte[] Crear(VentaConsulta d)
        {
            var filas = new List<string>
            {
                "POS MULTI-BODEGA - TICKET",
                "Venta: " + d.Venta.VentaId,
                "Fecha UTC: " + d.Venta.Fecha.ToString("yyyy-MM-dd HH:mm"),
                "Bodega: " + d.Venta.Bodega,
                "-----------------------------------------"
            };
            filas.AddRange(d.Lineas.Select(x => x.Producto + "  x" + x.Cantidad + "  S/" + x.Subtotal.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)));
            filas.Add("-----------------------------------------");
            filas.Add("TOTAL S/ " + d.Venta.Total.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
            filas.Add("Pago: " + d.Venta.MedioPago);
            filas.Add("Documento de venta interno - no fiscal");
            var stream = new StringBuilder();
            stream.Append("BT /F1 11 Tf 42 790 Td 15 TL\n");
            foreach (var f in filas.Take(43))
                stream.Append("(").Append(Limpiar(f.Length > 88 ? f.Substring(0, 88) : f)).Append(") Tj T*\n");
            stream.Append("ET\n");
            string contenido = stream.ToString();
            var objetos = new[]
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
                "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>",
                "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
                "<< /Length " + Encoding.ASCII.GetByteCount(contenido) + " >>\nstream\n" + contenido + "endstream"
            };
            using (var ms = new MemoryStream())
            {
                Action<string> w = s =>
                {
                    var b = Encoding.ASCII.GetBytes(s);
                    ms.Write(b, 0, b.Length);
                };
                w("%PDF-1.4\n");
                var pos = new List<long>
                {
                    0
                };
                for (int i = 0; i < objetos.Length; i++)
                {
                    pos.Add(ms.Position);
                    w((i + 1) + " 0 obj\n" + objetos[i] + "\nendobj\n");
                }

                long xref = ms.Position;
                w("xref\n0 " + (objetos.Length + 1) + "\n0000000000 65535 f \n");
                for (int i = 1; i < pos.Count; i++)
                    w(pos[i].ToString("D10") + " 00000 n \n");
                w("trailer\n<< /Size " + (objetos.Length + 1) + " /Root 1 0 R >>\nstartxref\n" + xref + "\n%%EOF");
                return ms.ToArray();
            }
        }
    }
}
