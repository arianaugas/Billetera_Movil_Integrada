using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace BilleteraMovil
{
    /// <summary>
    /// Formulario principal. Recoge los datos de entrada, llama a la lógica a través de
    /// IProcesadorTransacciones y muestra cola, pila, historial, reintentos e indicadores.
    /// No contiene reglas de negocio: las validaciones V1 a V10 viven en la capa de lógica.
    /// </summary>
    public partial class FormPrincipal : Form
    {
        private readonly IProcesadorTransacciones _procesador;

        public FormPrincipal(IProcesadorTransacciones procesador)
        {
            _procesador = procesador;
            InitializeComponent();
            ConfigurarTablas();
            AplicarEstilo();
            ConfigurarComercio();
        }

        // ------------------------------------------------------------------
        // Eventos
        // ------------------------------------------------------------------

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            cmbMedio.SelectedIndex = 1; // Yape
            ActualizarEstadoConexion();
            Refrescar();
            AgregarMensaje(true, "Caja lista para registrar operaciones.");
        }

        private void chkInternet_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarEstadoConexion();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (ComercioActivo)
            {
                EjecutarConResultado(() => comercio!.RegistrarVenta(txtPagador.Text.Trim(), cmbMedio.Text));
                ActualizarCarrito();
                return;
            }
            string medio;
            string detalle;
            ObtenerMedio(out medio, out detalle);
            decimal importe = nudImporte.Value;
            string cliente = txtPagador.Text.Trim();

            EjecutarConResultado(delegate
            {
                return _procesador.RegistrarOperacion("pago", medio, detalle, importe, cliente, "");
            });
        }

        private void btnAtenderSiguiente_Click(object sender, EventArgs e)
        {
            EjecutarConResultado(delegate
            {
                return _procesador.AtenderSiguiente(chkInternet.Checked);
            });
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (dgvCola.SelectedRows.Count != 1)
            {
                AgregarMensaje(false, "Seleccione una solicitud en la tabla para cancelarla.");
                return;
            }

            // La columna 0 identifica la solicitud; no usar la columna Pago referido.
            string codigo = Convert.ToString(dgvCola.SelectedRows[0].Cells[0].Value,
                CultureInfo.InvariantCulture) ?? string.Empty;
            EjecutarConResultado(delegate
            {
                return _procesador.CancelarSolicitud(codigo);
            });
        }

        private void btnAtenderTodo_Click(object sender, EventArgs e)
        {
            try
            {
                int total = _procesador.ObtenerIndicadores().EnCola;
                if (total == 0)
                {
                    AgregarMensaje(false, "No hay operaciones por atender.");
                    return;
                }
                // Se atiende exactamente la cantidad que había en cola (evita bucles infinitos).
                for (int i = 0; i < total; i++)
                {
                    ResultadoOperacion r = _procesador.AtenderSiguiente(chkInternet.Checked);
                    AgregarMensaje(r.Exito, r.Mensaje);
                }
            }
            catch (Exception ex)
            {
                AgregarMensaje(false, "Error inesperado: " + ex.Message);
            }
            Refrescar();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            txtResultadoConsulta.Clear();
            try
            {
                ResultadoConsulta resultado = _procesador.ConsultarOperacion(txtCodigo.Text);
                AgregarMensaje(resultado.Exito, resultado.Mensaje);

                if (!resultado.Exito || resultado.Operacion == null)
                {
                    txtResultadoConsulta.Text = resultado.Mensaje;
                    return;
                }

                OperacionVista pago = resultado.Operacion;
                txtResultadoConsulta.Text =
                    "Estado al consultar (sin actualización automática)" + Environment.NewLine +
                    "Lectura: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture) + Environment.NewLine +
                    "Código: " + pago.Codigo + Environment.NewLine +
                    "Cliente: " + ValorOGuion(pago.Cliente) + Environment.NewLine +
                    "Medio: " + pago.Medio + Environment.NewLine +
                    "Monto: " + Dinero(pago.Monto) + Environment.NewLine +
                    "Estado: " + pago.Estado + Environment.NewLine +
                    "Reintentos: " + pago.Intentos;
            }
            catch (Exception ex)
            {
                txtResultadoConsulta.Text = "No se pudo completar la consulta.";
                AgregarMensaje(false, "Error inesperado: " + ex.Message);
            }
            // Es solo lectura: no atiende la cola ni cambia la pestaña o sus tablas.
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {
            txtResultadoConsulta.Clear();
        }

        private void btnRevertir_Click(object sender, EventArgs e)
        {
            try
            {
                // El contrato devuelve la pila del tope a la base. No se lee la selección ni txtCodigo.
                IList<OperacionVista> pila = _procesador.ObtenerPila();
                if (pila.Count == 0)
                {
                    AgregarMensaje(false, "No hay abonos completados por revertir.");
                    return;
                }
                // Capturar antes de confirmar: nunca sustituir el pago si cambia el tope mientras espera.
                string codigoPago = pila[0].Codigo;
                string montoPago = Dinero(pila[0].Monto);
                string cliente = ValorOGuion(pila[0].Cliente);
                DialogResult respuesta = MessageBox.Show(TopLevelControl ?? this,
                    "¿Solicitar la reversa del último abono?" + Environment.NewLine + Environment.NewLine +
                    "Código: " + codigoPago + Environment.NewLine +
                    "Cliente: " + cliente + Environment.NewLine +
                    "Monto: " + montoPago + Environment.NewLine + Environment.NewLine +
                    "La solicitud se enviará a Caja. Se aplicará solo si este pago sigue siendo el último al atender.",
                    "Confirmar reversa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                if (respuesta != DialogResult.Yes)
                {
                    AgregarMensaje(true, "No se envió la solicitud de reversa.");
                    return;
                }
                EjecutarConResultado(delegate
                {
                    ResultadoOperacion r = _procesador.RegistrarOperacion("reversa", "", "", 0m, "", codigoPago);
                    if (!r.Exito) return r;
                    return new ResultadoOperacion(true, "Solicitud " + r.Codigo + " de reversa del pago " +
                        codigoPago + " enviada a Caja; se validará el último abono al atender.", r.Codigo);
                });
            }
            catch (Exception ex)
            {
                AgregarMensaje(false, "No se pudo solicitar la reversa: " + ex.Message);
            }
        }

        private void btnReintentar_Click(object sender, EventArgs e)
        {
            EjecutarConResultado(delegate
            {
                return _procesador.ReintentarPendientes(chkInternet.Checked);
            });
        }

        private void rbHistorial_CheckedChanged(object sender, EventArgs e)
        {
            // Solo se refresca cuando el botón queda marcado.
            RadioButton rb = sender as RadioButton;
            if (rb != null && rb.Checked)
            {
                RefrescarHistorial();
            }
        }

        // ------------------------------------------------------------------
        // Apoyo
        // ------------------------------------------------------------------

        // Ejecuta una acción de la lógica, muestra su mensaje y refresca las estructuras.
        private void EjecutarConResultado(Func<ResultadoOperacion> accion)
        {
            try
            {
                ResultadoOperacion r = accion();
                AgregarMensaje(r.Exito, r.Mensaje);
            }
            catch (Exception ex)
            {
                AgregarMensaje(false, "Error inesperado: " + ex.Message);
            }
            Refrescar();
        }

        // Yape, Plin y SIP viajan como medio "app" con su nombre en el detalle.
        private void ObtenerMedio(out string medio, out string detalle)
        {
            string elegido = cmbMedio.SelectedItem == null ? "" : cmbMedio.SelectedItem.ToString();
            detalle = "";
            if (elegido == "Efectivo")
            {
                medio = "efectivo";
            }
            else if (elegido == "Tarjeta")
            {
                medio = "tarjeta";
            }
            else
            {
                medio = "app";
                detalle = elegido;
            }
        }

        private void ActualizarEstadoConexion()
        {
            if (chkInternet.Checked)
            {
                lblEstadoConexion.Text = "Estado: CONECTADO (simulación)";
                lblEstadoConexion.ForeColor = Paleta.Azul;
            }
            else
            {
                lblEstadoConexion.Text = "Estado: SIN SEÑAL (simulación)";
                lblEstadoConexion.ForeColor = Paleta.Rojo;
            }
        }

        // Mensajes correctos en azul, rechazos y errores en rojo.
        private void AgregarMensaje(bool exito, string mensaje)
        {
            string linea = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + mensaje + Environment.NewLine;
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.SelectionLength = 0;
            txtLog.SelectionColor = exito ? Paleta.Texto : Paleta.Rojo;
            txtLog.AppendText(linea);
            txtLog.SelectionColor = txtLog.ForeColor;
            txtLog.ScrollToCaret();
        }

        // ------------------------------------------------------------------
        // Tablas
        // ------------------------------------------------------------------

        private void ConfigurarTablas()
        {
            AgregarColumnas(dgvCola, "Código", "Tipo", "Cliente", "Medio", "Monto", "Pago referido");
            AgregarColumnas(dgvPila, "Código", "Cliente", "Medio", "Monto", "Hora");
            AgregarColumnas(dgvPendientes, "Código", "Cliente", "Medio", "Monto", "Intentos");
            AgregarColumnas(dgvHistorial, "Código", "Tipo", "Cliente", "Medio", "Monto", "Estado", "Hora");
        }

        private static void AgregarColumnas(DataGridView tabla, params string[] nombres)
        {
            tabla.Columns.Clear();
            foreach (string nombre in nombres)
            {
                tabla.Columns.Add(nombre, nombre);
            }
        }

        private static string Dinero(decimal monto)
        {
            return "S/ " + monto.ToString("0.00", CultureInfo.InvariantCulture);
        }

        private static string ValorOGuion(string texto)
        {
            return string.IsNullOrEmpty(texto) ? "—" : texto;
        }

        private void Refrescar()
        {
            LlenarCola(_procesador.ObtenerCola());
            LlenarPila(_procesador.ObtenerPila());
            LlenarPendientes(_procesador.ObtenerReintentos());
            RefrescarHistorial();

            IndicadoresSistema ind = _procesador.ObtenerIndicadores();
            lblPagos.Text = "Pagos: " + ind.TotalPagos + "   |";
            lblPorAtender.Text = "Por atender: " + ind.EnCola + "   |";
            lblConfirmados.Text = "Confirmados: " + ind.Confirmados + "   |";
            lblRevertidos.Text = "Revertidos: " + ind.Reversas + "   |";
            lblPendientes.Text = "Pendientes: " + ind.Pendientes + "   |";
            lblPendientes.ForeColor = ind.Pendientes > 0 ? Paleta.Rojo : Paleta.AzulOscuro;
            lblEspera.Text = "Espera prom.: " + ind.EsperaPromedioSeg.ToString("0.0", CultureInfo.InvariantCulture) + " s";
            if (ComercioActivo) lblPorAtender.Text = "Por atender: " + ind.EnCola + " | Revisión: " + ind.EnRevision + " |";
            if (ComercioActivo) ActualizarProductos();
        }

        private void RefrescarHistorial()
        {
            IList<OperacionVista> datos = rbCronologico.Checked
                ? _procesador.ObtenerHistorialAdelante()
                : _procesador.ObtenerHistorialAtras();

            dgvHistorial.Rows.Clear();
            if (datos == null) return;
            foreach (OperacionVista o in datos)
            {
                int fila = dgvHistorial.Rows.Add(o.Codigo, o.Tipo, ValorOGuion(o.Cliente), ValorOGuion(o.Medio),
                                      Dinero(o.Monto), o.Estado, o.Hora);
                if (ComercioActivo)
                {
                    dgvHistorial.Rows[fila].Cells["Autor"].Value = o.Autor;
                    dgvHistorial.Rows[fila].Cells["AtendidoPor"].Value = o.AtendidoPor;
                }
            }
            if (ComercioActivo) ActualizarDetalleSeleccionado();
        }

        private void LlenarCola(IList<OperacionVista> datos)
        {
            dgvCola.Rows.Clear();
            if (datos == null) return;
            foreach (OperacionVista o in datos)
            {
                int fila = dgvCola.Rows.Add(o.Codigo, o.Tipo, ValorOGuion(o.Cliente), ValorOGuion(o.Medio),
                                 Dinero(o.Monto), ValorOGuion(o.PagoReferido));
                if (ComercioActivo) dgvCola.Rows[fila].Cells["Estado"].Value = o.Estado;
            }
            if (ComercioActivo)
                foreach (OperacionVista o in comercio!.Revision())
                {
                    int fila = dgvCola.Rows.Add(o.Codigo, o.Tipo, o.Cliente, o.Medio, Dinero(o.Monto), o.PagoReferido);
                    dgvCola.Rows[fila].Cells["Estado"].Value = o.Estado;
                    dgvCola.Rows[fila].Cells["Observacion"].Value = o.Observacion;
                }
        }

        private void LlenarPila(IList<OperacionVista> datos)
        {
            dgvPila.Rows.Clear();
            if (datos == null) return;
            foreach (OperacionVista o in datos)
            {
                dgvPila.Rows.Add(o.Codigo, ValorOGuion(o.Cliente), ValorOGuion(o.Medio), Dinero(o.Monto), o.Hora);
            }
        }

        private void LlenarPendientes(IList<OperacionVista> datos)
        {
            dgvPendientes.Rows.Clear();
            if (datos == null) return;
            foreach (OperacionVista o in datos)
            {
                dgvPendientes.Rows.Add(o.Codigo, ValorOGuion(o.Cliente), ValorOGuion(o.Medio),
                                       Dinero(o.Monto), o.Intentos + " de 3");
            }
        }

        // ------------------------------------------------------------------
        // Estilo: azul, rojo y blanco (ver Paleta.cs)
        // ------------------------------------------------------------------

        private void AplicarEstilo()
        {
            BackColor = Paleta.Blanco;
            Font = new Font("Segoe UI", 9F);

            // El encabezado (logo, franja azul y zona roja) lo dibuja EncabezadoPanel.
            pnlFranja.BackColor = Paleta.Azul;

            pnlStats.BackColor = Paleta.AzulClaro;
            Label[] stats = { lblPagos, lblPorAtender, lblConfirmados, lblRevertidos, lblPendientes, lblEspera };
            foreach (Label l in stats)
            {
                l.ForeColor = Paleta.AzulOscuro;
                l.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }

            Label[] titulos = { lblNuevoCobro, lblSolicitudes, lblConsultaTitulo, lblPilaTitulo,
                                lblPendTitulo, lblHistTitulo, lblActividad };
            foreach (Label l in titulos)
            {
                l.ForeColor = Paleta.AzulOscuro;
                l.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            }
            lblPendTitulo.ForeColor = Paleta.Rojo;

            Label[] campos = { lblId, lblImporte, lblForma, lblCodigo, lblResultadoConsulta };
            foreach (Label l in campos)
            {
                l.ForeColor = Paleta.AzulOscuro;
                l.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }

            Label[] ayudas = { lblAyudaInternet, lblCodigoAuto, lblAyudaConsulta };
            foreach (Label l in ayudas)
            {
                l.ForeColor = Paleta.Gris;
            }

            lblEstadoConexion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkInternet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkInternet.ForeColor = Paleta.AzulOscuro;

            tabCaja.BackColor = Paleta.Blanco;
            tabPagos.BackColor = Paleta.Blanco;
            tabPendientes.BackColor = Paleta.Blanco;
            tabHistorial.BackColor = Paleta.Blanco;
            pnlLog.BackColor = Paleta.Blanco;

            txtLog.BackColor = Paleta.Blanco;
            txtLog.ForeColor = Paleta.Texto;
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.Font = new Font("Segoe UI", 9F);

            txtResultadoConsulta.BackColor = Paleta.AzulClaro;
            txtResultadoConsulta.ForeColor = Paleta.Texto;

            EstiloTabla(dgvCola, Paleta.Azul);
            EstiloTabla(dgvPila, Paleta.Azul);
            EstiloTabla(dgvPendientes, Paleta.Rojo);
            EstiloTabla(dgvHistorial, Paleta.Azul);

            EstiloBoton(btnAgregar, Paleta.Azul, Paleta.Blanco, false);
            EstiloBoton(btnAtenderSiguiente, Paleta.Azul, Paleta.Blanco, false);
            EstiloBoton(btnAtenderTodo, Paleta.Blanco, Paleta.AzulOscuro, true);
            EstiloBoton(btnCancelar, Paleta.Blanco, Paleta.Rojo, true);
            EstiloBoton(btnConsultar, Paleta.Azul, Paleta.Blanco, false);
            EstiloBoton(btnRevertir, Paleta.Rojo, Paleta.Blanco, false);
            EstiloBoton(btnReintentar, Paleta.Rojo, Paleta.Blanco, false);
        }

        private static void EstiloBoton(Button b, Color fondo, Color texto, bool conBorde)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = fondo;
            b.ForeColor = texto;
            b.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = conBorde ? 1 : 0;
            b.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 222);
        }

        private static void EstiloTabla(DataGridView t, Color acento)
        {
            t.EnableHeadersVisualStyles = false;
            t.BackgroundColor = Paleta.Blanco;
            t.BorderStyle = BorderStyle.None;
            t.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            t.GridColor = Color.FromArgb(220, 228, 240);
            t.RowHeadersVisible = false;
            t.AllowUserToAddRows = false;
            t.AllowUserToDeleteRows = false;
            t.AllowUserToResizeRows = false;
            t.ReadOnly = true;
            t.MultiSelect = false;
            t.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            t.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            t.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            t.ColumnHeadersHeight = 34;
            t.RowTemplate.Height = 30;

            t.ColumnHeadersDefaultCellStyle.BackColor = Paleta.AzulClaro;
            t.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.AzulOscuro;
            t.ColumnHeadersDefaultCellStyle.SelectionBackColor = Paleta.AzulClaro;
            t.ColumnHeadersDefaultCellStyle.SelectionForeColor = Paleta.AzulOscuro;
            t.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            t.DefaultCellStyle.BackColor = Paleta.Blanco;
            t.DefaultCellStyle.ForeColor = Paleta.Texto;
            t.DefaultCellStyle.SelectionBackColor = acento;
            t.DefaultCellStyle.SelectionForeColor = Paleta.Blanco;
            t.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 253);
        }
    }
}
