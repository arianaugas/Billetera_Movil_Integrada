using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace BilleteraMovil
{
    // Solo presentación: recibe una instantánea calculada por el adaptador.
    internal sealed class ResumenDashboardControl : UserControl
    {
        private readonly Panel contenido = new Panel
        {
            Dock = DockStyle.Fill, AutoScroll = true,
            Padding = new Padding(14), BackColor = Paleta.AzulClaro
        };
        private readonly TableLayoutPanel tarjetas = new TableLayoutPanel
        { Margin = Padding.Empty, ColumnCount = 4, RowCount = 2 };
        private readonly Panel[] paneles = new Panel[8];
        private readonly Label[] valores = new Label[8];
        private readonly ToolTip ayudas = new ToolTip();
        private readonly Panel alertas = new Panel { Height = 225, BackColor = Color.White, Margin = new Padding(0, 10, 0, 8) };
        private readonly DataGridView tabla = UiComercio.Tabla();
        private readonly Label estadoAlertas = new Label
        { Dock = DockStyle.Top, Height = 28, ForeColor = Paleta.Gris, Padding = new Padding(14, 5, 0, 0) };
        private readonly Label sinAlertas = new Label
        {
            Text = "Sin alertas: los productos activos están por encima de su mínimo.",
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Paleta.AzulOscuro, BackColor = Color.White
        };
        private readonly Label memoria = new Label
        {
            Text = "Prototipo en memoria · Cerrar la aplicación elimina los datos. Cerrar sesión no reinicia la caja.",
            Height = 44, ForeColor = Paleta.Gris, Margin = new Padding(2, 5, 2, 8)
        };
        private bool ajustando;
        private bool scrollPendiente;
        private int anchoAnterior;
        internal ResumenDashboardControl()
        {
            Dock = DockStyle.Fill; BackColor = Color.White;
            string[] titulos = { "VENTAS REGISTRADAS", "CONFIRMADAS", "REVERTIDAS", "POR ATENDER",
                "PENDIENTES DE CONEXIÓN", "EN REVISIÓN", "IMPORTE NETO", "STOCK BAJO" };
            string[] descripciones =
            {
                "Pagos recibidos, incluidos cancelados y revertidos.",
                "Pagos completados que no fueron revertidos.",
                "Pagos cuya reversa fue aplicada.",
                "Solicitudes EnCola, incluidas las reversas.",
                "Operaciones pendientes de un reintento de conexión.",
                "Solicitudes que requieren aprobación manual.",
                "Movimientos positivos menos reversas aplicadas.",
                "Productos activos con stock igual o menor al mínimo."
            };
            for (int i = 0; i < paneles.Length; i++)
            {
                var tarjeta = new Panel { BackColor = Color.White, Margin = new Padding(5), Dock = DockStyle.Fill };
                var acento = new Panel { Dock = DockStyle.Top, Height = 4,
                    BackColor = i == 2 || i == 4 || i == 5 || i == 7 ? Paleta.Rojo : Paleta.Azul };
                var titulo = new Label { Text = titulos[i], AutoEllipsis = true, Location = new Point(16, 15),
                    Height = 18, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Paleta.Gris };
                var valor = new Label { Text = "0", AutoEllipsis = true, Location = new Point(14, 37), Height = 42,
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 23, FontStyle.Bold), ForeColor = i == 7 ? Paleta.Rojo : Paleta.AzulOscuro };
                var descripcion = new Label { Text = descripciones[i], AutoEllipsis = true,
                    Location = new Point(16, 83), Height = 26,
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 8), ForeColor = Paleta.Gris };
                tarjeta.Controls.Add(titulo); tarjeta.Controls.Add(valor); tarjeta.Controls.Add(descripcion); tarjeta.Controls.Add(acento);
                tarjeta.Resize += (_, _) =>
                { titulo.Width = Math.Max(10, tarjeta.Width - 32); valor.Width = Math.Max(10, tarjeta.Width - 28);
                  descripcion.Width = Math.Max(10, tarjeta.Width - 32); };
                tarjeta.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, tarjeta.ClientRectangle, Paleta.AzulClaro, ButtonBorderStyle.Solid);
                ayudas.SetToolTip(titulo, descripciones[i]); ayudas.SetToolTip(descripcion, descripciones[i]);
                paneles[i] = tarjeta; valores[i] = valor; tarjetas.Controls.Add(tarjeta);
            }
            tabla.AutoGenerateColumns = false;
            tabla.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Codigo", HeaderText = "Código", FillWeight = 90 });
            tabla.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nombre", HeaderText = "Producto", FillWeight = 220 });
            tabla.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Stock", HeaderText = "Stock actual", FillWeight = 75 });
            tabla.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Minimo", HeaderText = "Mínimo", FillWeight = 75 });
            var tituloAlertas = new Label { Text = "ALERTAS DE INVENTARIO", Dock = DockStyle.Top, Height = 36,
                Padding = new Padding(14, 10, 0, 0), Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Paleta.AzulOscuro };
            var zonaTabla = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 12, 10), BackColor = Color.White };
            zonaTabla.Controls.Add(tabla); zonaTabla.Controls.Add(sinAlertas);
            alertas.Controls.Add(zonaTabla); alertas.Controls.Add(estadoAlertas); alertas.Controls.Add(tituloAlertas);
            contenido.Controls.Add(tarjetas); contenido.Controls.Add(alertas); contenido.Controls.Add(memoria);
            Controls.Add(contenido);
            contenido.SizeChanged += (_, _) => { Ajustar(); ActualizarScrollDespuesDeLayout(); };
            contenido.HandleCreated += (_, _) => ActualizarScrollDespuesDeLayout();
            Ajustar();
        }
        private void ActualizarScrollDespuesDeLayout()
        {
            if (scrollPendiente || !contenido.IsHandleCreated || contenido.IsDisposed) return;
            scrollPendiente = true;
            contenido.BeginInvoke((Action)(() =>
            {
                scrollPendiente = false;
                if (!contenido.IsDisposed) contenido.PerformLayout();
            }));
        }
        private void Ajustar()
        {
            if (ajustando) return;
            int ancho = Math.Max(260, contenido.Width - contenido.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 10);
            if (ancho == anchoAnterior) return;
            ajustando = true;
            try
            {
                contenido.AutoScrollPosition = Point.Empty;
                anchoAnterior = ancho;
                int columnas = ancho >= 950 ? 4 : 2;
                tarjetas.SuspendLayout();
                tarjetas.ColumnCount = columnas; tarjetas.RowCount = 8 / columnas;
                tarjetas.ColumnStyles.Clear(); tarjetas.RowStyles.Clear();
                for (int i = 0; i < columnas; i++) tarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columnas));
                for (int i = 0; i < tarjetas.RowCount; i++) tarjetas.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
                for (int i = 0; i < paneles.Length; i++) tarjetas.SetCellPosition(paneles[i], new TableLayoutPanelCellPosition(i % columnas, i / columnas));
                tarjetas.Width = ancho; tarjetas.Height = tarjetas.RowCount * 125;
                tarjetas.Location = new Point(14, 14);
                tarjetas.ResumeLayout(true);
                alertas.SetBounds(14, tarjetas.Bottom + 10, ancho, alertas.Height);
                memoria.SetBounds(14, alertas.Bottom + 10, ancho, memoria.Height);
                contenido.AutoScrollMinSize = new Size(0, memoria.Bottom + 14);
            }
            finally { ajustando = false; }
            contenido.PerformLayout(); // aplica el nuevo tamaño virtual después del redimensionado
        }
        internal void Mostrar(DashboardVista datos)
        {
            string[] textos = { datos.VentasRecibidas.ToString(), datos.Confirmadas.ToString(), datos.Revertidas.ToString(),
                datos.EnCola.ToString(), datos.PendientesConexion.ToString(), datos.EnRevision.ToString(),
                "S/ " + datos.ImporteNeto.ToString("F2", CultureInfo.InvariantCulture), datos.ProductosStockBajo.ToString() };
            for (int i = 0; i < valores.Length; i++)
            { valores[i].Text = textos[i]; ayudas.SetToolTip(valores[i], textos[i]); }
            valores[7].ForeColor = datos.ProductosStockBajo > 0 ? Paleta.Rojo : Paleta.AzulOscuro;
            var filas = new List<ProductoVista>();
            foreach (ProductoVista p in datos.StockBajo) filas.Add(p);
            UiComercio.Cargar(tabla, filas);
            estadoAlertas.Text = datos.ProductosStockBajo == 0 ? "Todo en orden" :
                datos.ProductosStockBajo + " producto(s) requieren revisión de existencias.";
            sinAlertas.Visible = datos.ProductosStockBajo == 0; tabla.Visible = !sinAlertas.Visible;
            Ajustar();
        }
        protected override void Dispose(bool disposing)
        { if (disposing) ayudas.Dispose(); base.Dispose(disposing); }
    }
}
