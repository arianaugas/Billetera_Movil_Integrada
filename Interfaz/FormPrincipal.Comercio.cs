using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BilleteraMovil
{
    public partial class FormPrincipal
    {
        private IComercio? comercio;
        private ComboBox? productoVenta;
        private NumericUpDown? cantidadVenta;
        private DataGridView? tablaCarrito;
        private DataGridView? tablaDetalle;
        private Label? stockVenta;
        private Panel? areaSinPestanas;
        private bool ajustandoArea;
        private bool ajusteAreaPendiente;
        private bool ComercioActivo => comercio?.ModoComercial == true;

        internal void PrepararComoModulo()
        {
            TopLevel = false; FormBorderStyle = FormBorderStyle.None; MinimumSize = Size.Empty;
            pnlEncabezado.Visible = false; pnlFranja.Visible = false;
            if (areaSinPestanas == null)
            {
                // Se recorta solo la cabecera. Las cuatro páginas y sus controles se conservan.
                areaSinPestanas = new Panel { Dock = DockStyle.None, BackColor = Paleta.Blanco };
                Controls.Remove(tabs);
                Controls.Add(areaSinPestanas);
                areaSinPestanas.SendToBack(); // mantiene resumen arriba y actividad abajo
                areaSinPestanas.Controls.Add(tabs);
                tabs.Dock = DockStyle.None;
                areaSinPestanas.SizeChanged += (_, _) => { AjustarAreaSinPestanas(); ProgramarAjusteArea(); };
                SizeChanged += (_, _) => ProgramarAjusteArea();
                pnlStats.SizeChanged += (_, _) => ProgramarAjusteArea();
                pnlLog.SizeChanged += (_, _) => ProgramarAjusteArea();
                tabs.HandleCreated += (_, _) => ProgramarAjusteArea();
                tabs.FontChanged += (_, _) => ProgramarAjusteArea();
                DpiChangedAfterParent += (_, _) => ProgramarAjusteArea();
                Shown += (_, _) => ProgramarAjusteArea();
                AjustarAreaSinPestanas();
            }
        }
        private void ProgramarAjusteArea()
        {
            if (ajustandoArea || ajusteAreaPendiente || !tabs.IsHandleCreated || tabs.IsDisposed) return;
            ajusteAreaPendiente = true;
            tabs.BeginInvoke((Action)(() =>
            {
                ajusteAreaPendiente = false;
                if (!IsDisposed && !tabs.IsDisposed) AjustarAreaSinPestanas();
            }));
        }
        internal void SeleccionarSeccion(string seccion)
        {
            tabs.SelectedTab = seccion switch
            {
                "Caja" => tabCaja,
                "Pagos y consultas" => tabPagos,
                "Pagos pendientes" => tabPendientes,
                "Historial" => tabHistorial,
                _ => throw new ArgumentException("Sección de ventas desconocida.")
            };
            AjustarAreaSinPestanas();
        }
        private void AjustarAreaSinPestanas()
        {
            if (areaSinPestanas == null || ajustandoArea || ClientSize.Width <= 0) return;
            ajustandoArea = true;
            try
            {
                // El área central no puede cubrir los paneles originales de resumen y actividad.
                int superior = pnlStats.Bottom;
                int inferior = pnlLog.Top;
                areaSinPestanas.SetBounds(0, superior, ClientSize.Width, Math.Max(0, inferior - superior));
                tabs.Width = areaSinPestanas.ClientSize.Width;
                int cabecera = tabs.DisplayRectangle.Top;
                tabs.SetBounds(0, -cabecera, areaSinPestanas.ClientSize.Width,
                    areaSinPestanas.ClientSize.Height + cabecera);
            }
            finally { ajustandoArea = false; }
        }
        internal void ActualizarModulo()
        {
            if (ComercioActivo) ActualizarCarrito();
            Refrescar();
        }
        private void ConfigurarComercio()
        {
            comercio = _procesador as IComercio;
            if (!ComercioActivo) return; // aspecto y flujo original de la API compatible
            dgvCola.Columns.Add("Estado", "Estado"); dgvCola.Columns.Add("Observacion", "Revisión");
            dgvHistorial.Columns.Add("Autor", "Solicitante"); dgvHistorial.Columns.Add("AtendidoPor", "Atendido por");
            lblNuevoCobro.Text = "Nueva venta · productos";
            productoVenta = new ComboBox { Location = new Point(16, 180), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            stockVenta = new Label { Location = new Point(16, 211), Width = 300, ForeColor = Paleta.AzulOscuro };
            cantidadVenta = new NumericUpDown { Location = new Point(16, 254), Width = 90, Minimum = 1, Maximum = 1000000, Value = 1 };
            var lblProducto = new Label { Text = "Producto (código independiente del OP)", Location = new Point(16, 159), AutoSize = true };
            var lblCantidad = new Label { Text = "Cantidad", Location = new Point(16, 233), AutoSize = true };
            var agregar = UiComercio.Boton("Agregar producto", () =>
            {
                if (productoVenta.SelectedItem is not ProductoVista p) throw new InvalidOperationException("Selecciona un producto.");
                comercio!.AgregarProducto(p.Codigo, (int)cantidadVenta.Value); ActualizarCarrito();
            });
            agregar.Location = new Point(114, 248); agregar.Size = new Size(202, 36);
            tablaCarrito = UiComercio.Tabla(); tablaCarrito.Dock = DockStyle.None;
            tablaCarrito.Location = new Point(16, 295); tablaCarrito.Size = new Size(300, 160);
            var quitar = UiComercio.Boton("Quitar línea", () =>
            {
                if (UiComercio.TieneSeleccion(tablaCarrito) &&
                    tablaCarrito.SelectedRows[0].DataBoundItem is DetalleVista d) comercio!.QuitarProducto(d.Codigo);
                ActualizarCarrito();
            });
            quitar.Location = new Point(16, 461); quitar.Width = 140;
            var limpiar = UiComercio.Boton("Vaciar carrito", () => { comercio!.VaciarCarrito(); ActualizarCarrito(); });
            limpiar.Location = new Point(165, 461); limpiar.Width = 150;
            lblId.Location = new Point(16, 509); txtPagador.Location = new Point(16, 530);
            lblForma.Location = new Point(16, 565); cmbMedio.Location = new Point(16, 587);
            lblImporte.Text = "Total calculado (S/)"; lblImporte.Location = new Point(16, 621);
            nudImporte.Location = new Point(16, 643); nudImporte.Enabled = false;
            lblCodigoAuto.Location = new Point(16, 680); btnAgregar.Location = new Point(16, 707);
            btnAgregar.Text = "Enviar venta a atención";
            pnlNuevoCobro.Controls.AddRange(new Control[] { lblProducto, productoVenta, stockVenta, lblCantidad,
                cantidadVenta, agregar, tablaCarrito, quitar, limpiar });
            productoVenta.SelectedIndexChanged += (_, _) =>
            {
                if (productoVenta.SelectedItem is ProductoVista p) stockVenta.Text = "Stock actual: " + p.Stock + " · S/ " + p.Precio.ToString("F2");
            };
            pnlBotonesCola.Height = 102;
            var aprobar = UiComercio.Boton("Reaprobar seleccionada", () =>
            {
                if (dgvCola.SelectedRows.Count != 1) throw new InvalidOperationException("Selecciona una venta EnRevision.");
                string codigo = Convert.ToString(dgvCola.SelectedRows[0].Cells[0].Value) ?? "";
                EjecutarConResultado(() => comercio!.Reaprobar(codigo));
            });
            aprobar.Location = new Point(0, 57); aprobar.Width = 220;
            pnlBotonesCola.Controls.Add(aprobar);
            var ayuda = new Label { Text = "EnRevision: no se cobra; reaprobar vuelve al final de FIFO.",
                Location = new Point(232, 65), Size = new Size(360, 32), ForeColor = Paleta.Gris };
            pnlBotonesCola.Controls.Add(ayuda);
            void AjustarBotones()
            {
                bool estrecho = pnlBotonesCola.ClientSize.Width < 520;
                pnlBotonesCola.Height = estrecho ? 140 : 102;
                btnCancelar.Location = estrecho ? new Point(0, 57) : new Point(310, 12);
                aprobar.Location = estrecho ? new Point(200, 57) : new Point(0, 57);
                aprobar.Width = estrecho ? 200 : 220;
                ayuda.Location = estrecho ? new Point(0, 105) : new Point(232, 65);
            }
            pnlBotonesCola.Resize += (_, _) => AjustarBotones();
            AjustarBotones();
            var detalles = new Panel { Dock = DockStyle.Bottom, Height = 210 };
            tablaDetalle = UiComercio.Tabla();
            var titulo = new Label { Text = "Detalles de la boleta seleccionada · código / producto / cantidad / precio / subtotal",
                Dock = DockStyle.Top, Height = 27, ForeColor = Paleta.AzulOscuro };
            detalles.Controls.Add(tablaDetalle); detalles.Controls.Add(titulo); tabHistorial.Controls.Add(detalles);
            dgvHistorial.SelectionChanged += (_, _) =>
                ActualizarDetalleSeleccionado();
            ActualizarProductos(); ActualizarCarrito();
        }
        private void ActualizarProductos()
        {
            if (!ComercioActivo) return;
            string? seleccionado = (productoVenta!.SelectedItem as ProductoVista)?.Codigo;
            var activos = new List<ProductoVista>();
            foreach (ProductoVista p in comercio!.Productos()) if (p.Activo) activos.Add(p);
            productoVenta!.DataSource = activos;
            for (int i = 0; i < activos.Count; i++)
                if (activos[i].Codigo == seleccionado) { productoVenta.SelectedIndex = i; break; }
        }
        private void ActualizarCarrito()
        {
            if (!ComercioActivo) return;
            var lineas = comercio!.Carrito(); UiComercio.Cargar(tablaCarrito!, lineas);
            decimal total = 0; foreach (var d in lineas) total = checked(total + d.Subtotal);
            nudImporte.Maximum = Math.Max(100000m, total);
            nudImporte.Value = total;
        }
        private void ActualizarDetalleSeleccionado()
        {
            if (!ComercioActivo || tablaDetalle == null) return;
            if (dgvHistorial.CurrentRow == null) { tablaDetalle.DataSource = null; return; }
            string codigo = Convert.ToString(dgvHistorial.CurrentRow.Cells[0].Value) ?? "";
            UiComercio.Ejecutar(() => UiComercio.Cargar(tablaDetalle, comercio!.Detalles(codigo)));
        }
    }
}
