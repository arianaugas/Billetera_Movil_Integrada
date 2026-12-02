using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BilleteraMovil
{
    internal sealed class RedAgenciasControl : UserControl, IModuloComercio
    {
        private readonly IRedAgencias servicio;
        private readonly DataGridView conexiones = UiComercio.Tabla();
        private readonly DataGridView avisos = UiComercio.Tabla();
        private readonly DataGridView recibidos = UiComercio.Tabla();
        private readonly ComboBox origen = new ComboBox { Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox destino = new ComboBox { Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly NumericUpDown tiempo = UiComercio.Numero();
        private readonly CheckBox disponible = new CheckBox { Text = "Conexión disponible", AutoSize = true, Checked = true };
        private readonly CheckBox perderAcuse = new CheckBox { Text = "Simular pérdida del primer acuse", AutoSize = true };
        private readonly TextBox ruta = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
            Font = new Font("Segoe UI", 13), BackColor = Color.White, ScrollBars = ScrollBars.Vertical };
        private readonly Label estado = new Label { Dock = DockStyle.Top, Height = 95,
            Padding = new Padding(10), ForeColor = Paleta.AzulOscuro, BackColor = Color.White };
        private readonly DiagramaRed diagrama = new DiagramaRed { Dock = DockStyle.Top, Height = 210 };

        internal RedAgenciasControl(IRedAgencias servicio)
        {
            this.servicio = servicio; Dock = DockStyle.Fill; BackColor = Color.White;
            tiempo.Minimum = 1; tiempo.Value = 1;
            conexiones.SelectionChanged += (_, _) =>
            {
                if (!UiComercio.TieneSeleccion(conexiones) ||
                    conexiones.SelectedRows[0].DataBoundItem is not ConexionVista c) return;
                tiempo.Value = c.TiempoMs; disponible.Checked = c.Disponible;
            };
            var editar = UiComercio.Barra(100);
            UiComercio.Campo(editar, "Tiempo simulado (ms)", tiempo);
            editar.Controls.Add(disponible);
            editar.Controls.Add(UiComercio.Boton("Aplicar a conexión seleccionada", () =>
            {
                if (!UiComercio.TieneSeleccion(conexiones) ||
                    conexiones.SelectedRows[0].DataBoundItem is not ConexionVista c)
                    throw new InvalidOperationException("Selecciona una conexión en la tabla.");
                servicio.ConfigurarConexionRed(c.Origen, c.Destino, (int)tiempo.Value, disponible.Checked);
                ruta.Clear(); Actualizar();
            }));
            editar.Controls.Add(UiComercio.Boton("Actualizar", Actualizar));

            var tabs = new TabControl { Dock = DockStyle.Fill };
            var red = new TabPage("Conexiones") { BackColor = Color.White };
            red.Controls.Add(conexiones); red.Controls.Add(editar); red.Controls.Add(diagrama);
            var caminos = new TabPage("Ruta mínima") { BackColor = Color.White };
            var consulta = UiComercio.Barra(110);
            UiComercio.Campo(consulta, "Origen", origen); UiComercio.Campo(consulta, "Destino", destino);
            consulta.Controls.Add(UiComercio.Boton("Calcular ruta (Dijkstra)", Calcular));
            origen.SelectedIndexChanged += (_, _) => ruta.Clear();
            destino.SelectedIndexChanged += (_, _) => ruta.Clear();
            caminos.Controls.Add(ruta); caminos.Controls.Add(consulta);
            var envios = new TabPage("Avisos y reintentos") { BackColor = Color.White };
            var acciones = UiComercio.Barra(100);
            acciones.Controls.Add(UiComercio.Boton("Procesar envíos / Reintentar", () =>
            {
                string mensaje = servicio.ProcesarEnviosRed(perderAcuse.Checked);
                perderAcuse.Checked = false; Actualizar(); estado.Text += Environment.NewLine + mensaje;
            }));
            acciones.Controls.Add(perderAcuse);
            acciones.Controls.Add(UiComercio.Boton("Actualizar avisos", Actualizar));
            envios.Controls.Add(avisos); envios.Controls.Add(estado); envios.Controls.Add(acciones);
            var central = new TabPage("Recibidos en CENTRAL") { BackColor = Color.White };
            central.Controls.Add(recibidos);
            tabs.TabPages.AddRange(new[] { red, caminos, envios, central });
            foreach (var tabla in new[] { conexiones, avisos, recibidos })
                ConfigurarColumnas(tabla);
            Controls.Add(tabs);
            Controls.Add(new Label { Dock = DockStyle.Bottom, Height = 58, Padding = new Padding(10),
                Text = "SIMULACIÓN EN MEMORIA · LOCAL es la caja actual; los demás puntos son tránsito y CENTRAL recibe registros.\n" +
                    "Sin inventarios por sucursal ni red bancaria real. Sincronizar no vuelve a cobrar.",
                ForeColor = Paleta.Texto, BackColor = Color.White });
            Controls.Add(UiComercio.Titulo("Red de agencias · comunicación simulada"));
            Actualizar();
        }
        private void Calcular()
        {
            if (origen.SelectedItem is not AgenciaVista a || destino.SelectedItem is not AgenciaVista b)
                throw new InvalidOperationException("Selecciona origen y destino.");
            ruta.Text = servicio.CalcularRutaRed(a.Codigo, b.Codigo).Mensaje;
        }
        public void Actualizar()
        {
            var enlaces = servicio.ConexionesRed();
            CargarTabla(conexiones, enlaces); diagrama.Enlaces = enlaces; diagrama.Invalidate();
            var envios = servicio.AvisosRed();
            CargarTabla(avisos, envios);
            var recepciones = servicio.RecepcionesRed(); CargarTabla(recibidos, recepciones);
            int pendientes = 0;
            foreach (var e in envios) if (e.Estado != "Recibido con acuse") pendientes++;
            estado.Text = pendientes + " aviso(s) pendientes · " + recepciones.Count +
                " recibido(s) en CENTRAL. FIFO: si falla el primero, los siguientes esperan.";
            if (origen.Items.Count == 0)
            {
                origen.DataSource = servicio.AgenciasRed(); destino.DataSource = servicio.AgenciasRed();
                origen.SelectedIndex = 0;
                for (int i = 0; i < destino.Items.Count; i++)
                    if (destino.Items[i] is AgenciaVista a && a.Codigo == "CENTRAL") destino.SelectedIndex = i;
            }
            ruta.Clear(); // Una ruta mostrada antes de cambiar enlaces no se presenta como vigente.
        }
        // Estado de presentación únicamente; no cambia las conexiones ni los avisos.
        private sealed class AnchosTabla
        {
            internal string[] Propiedades = Array.Empty<string>();
            internal int[] Anchos = Array.Empty<int>();
        }
        private static void ConfigurarColumnas(DataGridView tabla)
        {
            var anchos = new AnchosTabla();
            tabla.Tag = anchos;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            tabla.AllowUserToResizeColumns = true; tabla.ScrollBars = ScrollBars.Both;
            tabla.DataBindingComplete += (_, _) => AplicarAnchos(tabla, anchos);
        }
        private static void CapturarAnchos(DataGridView tabla, AnchosTabla estado)
        {
            if (tabla.Columns.Count == 0) return; // Desvincular no debe borrar los anchos anteriores.
            estado.Propiedades = new string[tabla.Columns.Count];
            estado.Anchos = new int[tabla.Columns.Count];
            for (int i = 0; i < tabla.Columns.Count; i++)
            {
                estado.Propiedades[i] = tabla.Columns[i].DataPropertyName;
                estado.Anchos[i] = tabla.Columns[i].Width;
            }
        }
        private static void AplicarAnchos(DataGridView tabla, AnchosTabla estado)
        {
            foreach (DataGridViewColumn columna in tabla.Columns)
            {
                columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                columna.Resizable = DataGridViewTriState.True;
                int anterior = -1;
                for (int i = 0; i < estado.Propiedades.Length; i++)
                    if (estado.Propiedades[i] == columna.DataPropertyName) { anterior = i; break; }
                if (anterior >= 0) columna.Width = estado.Anchos[anterior];
                else
                {
                    // Ajustar solo columnas nuevas. Luego el usuario conserva su ancho manual.
                    tabla.AutoResizeColumn(columna.Index, DataGridViewAutoSizeColumnMode.DisplayedCells);
                    columna.Width = Math.Min(320, columna.Width);
                }
            }
            CapturarAnchos(tabla, estado);
        }
        private static void CargarTabla<T>(DataGridView tabla, IList<T> datos)
        {
            var estado = (AnchosTabla)tabla.Tag!;
            CapturarAnchos(tabla, estado);
            UiComercio.Cargar(tabla, datos);
            AplicarAnchos(tabla, estado);
        }

        private sealed class DiagramaRed : Control
        {
            internal IList<ConexionVista> Enlaces = new List<ConexionVista>();
            internal DiagramaRed() { DoubleBuffered = true; BackColor = Color.White; }
            private Point Punto(string codigo) => codigo switch
            {
                "LOCAL" => new Point(85, 105), "CENTRAL" => new Point(Math.Max(400, Width - 95), 105),
                "AGENCIA-B" => new Point(Math.Max(240, Width / 2), 40),
                _ => new Point(Math.Max(240, Width / 2), 172)
            };
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e); e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                foreach (var c in Enlaces)
                {
                    Point a = Punto(c.Origen), b = Punto(c.Destino);
                    using var pen = new Pen(c.Disponible ? Paleta.Azul : Paleta.Rojo, 2);
                    if (!c.Disponible) pen.DashStyle = DashStyle.Dash;
                    e.Graphics.DrawLine(pen, a, b);
                    string texto = c.TiempoMs + " ms" + (c.Disponible ? "" : " · caída");
                    SizeF size = e.Graphics.MeasureString(texto, Font);
                    float x = (a.X + b.X - size.Width) / 2, y = (a.Y + b.Y) / 2 - 14;
                    e.Graphics.FillRectangle(Brushes.White, x, y, size.Width, size.Height);
                    using var brush = new SolidBrush(c.Disponible ? Paleta.AzulOscuro : Paleta.Rojo);
                    e.Graphics.DrawString(texto, Font, brush, x, y);
                }
                foreach (string codigo in new[] { "LOCAL", "AGENCIA-B", "CORRESPONSAL", "CENTRAL" })
                {
                    Point p = Punto(codigo);
                    using var fondo = new SolidBrush(Paleta.AzulClaro);
                    e.Graphics.FillEllipse(fondo, p.X - 56, p.Y - 23, 112, 46);
                    using var tinta = new SolidBrush(Paleta.AzulOscuro);
                    SizeF size = e.Graphics.MeasureString(codigo, Font);
                    e.Graphics.DrawString(codigo, Font, tinta, p.X - size.Width / 2, p.Y - size.Height / 2);
                }
            }
        }
    }
}
