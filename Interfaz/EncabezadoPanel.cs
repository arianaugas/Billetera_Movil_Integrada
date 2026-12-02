using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace BilleteraMovil
{
    /// <summary>
    /// Encabezado dibujado por código: logo de Vistony sobre fondo blanco, franja azul en
    /// diagonal y zona roja con el nombre ALEXANDRA OIL (amarillo y blanco).
    /// Se adapta al ancho de la ventana: la zona roja siempre queda pegada a la derecha.
    /// </summary>
    public class EncabezadoPanel : Panel
    {
        private Image _logo;

        public EncabezadoPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            try
            {
                byte[] datos = Convert.FromBase64String(LogoVistony.Base64);
                using (MemoryStream ms = new MemoryStream(datos))
                using (Image temporal = Image.FromStream(ms))
                {
                    _logo = new Bitmap(temporal); // copia, para poder cerrar el flujo
                }
            }
            catch (Exception)
            {
                _logo = null; // si falla, se dibuja el texto VISTONY
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _logo != null)
            {
                _logo.Dispose();
                _logo = null;
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.Clear(Paleta.Blanco);

            int w = Width;
            int h = Height;
            int anchoRojo = Math.Min(560, (int)(w * 0.55));
            int inclinacion = (int)(h * 0.75);      // cuánto se desplaza la diagonal de arriba a abajo
            int rojoX = w - anchoRojo;              // borde superior izquierdo de la zona roja

            // Zona roja con degradado
            Point[] rojo =
            {
                new Point(rojoX, 0), new Point(w, 0), new Point(w, h), new Point(rojoX - inclinacion, h)
            };
            Rectangle cajaRojo = new Rectangle(rojoX - inclinacion, 0, anchoRojo + inclinacion, h);
            using (LinearGradientBrush pincel = new LinearGradientBrush(cajaRojo, Paleta.RojoVivo, Paleta.Rojo, 0f))
            {
                g.FillPolygon(pincel, rojo);
            }

            // Franja azul paralela a la zona roja
            int azulDer = rojoX - 22;
            int azulAncho = 62;
            Point[] azul =
            {
                new Point(azulDer - azulAncho, 0), new Point(azulDer, 0),
                new Point(azulDer - inclinacion, h), new Point(azulDer - inclinacion - azulAncho, h)
            };
            using (SolidBrush pincelAzul = new SolidBrush(Paleta.Azul))
            {
                g.FillPolygon(pincelAzul, azul);
            }

            // Logo (o texto de respaldo) centrado en la zona blanca
            int limiteBlanco = azulDer - inclinacion - azulAncho;
            DibujarLogo(g, limiteBlanco, h);

            // Nombre del negocio centrado en la zona roja
            DibujarTitulo(g, rojoX, w, h);
        }

        private void DibujarLogo(Graphics g, int limiteBlanco, int h)
        {
            if (_logo != null)
            {
                int altoLogo = h - 14;
                int anchoLogo = (int)(_logo.Width * (altoLogo / (float)_logo.Height));
                int x = Math.Max(8, (limiteBlanco - anchoLogo) / 2);
                g.DrawImage(_logo, new Rectangle(x, (h - altoLogo) / 2, anchoLogo, altoLogo));
                return;
            }

            using (Font fuente = new Font("Segoe UI", 22F, FontStyle.Bold | FontStyle.Italic))
            using (SolidBrush pincel = new SolidBrush(Paleta.Rojo))
            {
                g.DrawString("VISTONY", fuente, pincel, 20, 10);
            }
        }

        private void DibujarTitulo(Graphics g, int rojoX, int w, int h)
        {
            StringFormat formato = StringFormat.GenericTypographic;
            float centroX = rojoX + (w - rojoX) / 2f + 14f;

            using (Font titulo = new Font("Segoe UI", 21F, FontStyle.Bold))
            using (Font subtitulo = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (SolidBrush amarillo = new SolidBrush(Paleta.Amarillo))
            using (SolidBrush blanco = new SolidBrush(Paleta.Blanco))
            {
                string parte1 = "ALEXANDRA";
                string parte2 = "OIL";
                float ancho1 = g.MeasureString(parte1, titulo, PointF.Empty, formato).Width;
                float ancho2 = g.MeasureString(parte2, titulo, PointF.Empty, formato).Width;
                float espacio = 10f;
                float inicio = centroX - (ancho1 + espacio + ancho2) / 2f;

                g.DrawString(parte1, titulo, amarillo, inicio, 6f, formato);
                g.DrawString(parte2, titulo, blanco, inicio + ancho1 + espacio, 6f, formato);

                string texto = "Sistema de caja y control de pagos";
                float anchoSub = g.MeasureString(texto, subtitulo, PointF.Empty, formato).Width;
                g.DrawString(texto, subtitulo, amarillo, centroX - anchoSub / 2f, 44f, formato);
            }
        }
    }
}
