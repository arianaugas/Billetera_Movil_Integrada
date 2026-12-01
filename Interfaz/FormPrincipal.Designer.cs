using System.Drawing;
using System.Windows.Forms;

namespace BilleteraMovil
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlEncabezado = new EncabezadoPanel();
            this.pnlFranja = new Panel();
            this.pnlStats = new FlowLayoutPanel();
            this.lblPagos = new Label();
            this.lblPorAtender = new Label();
            this.lblConfirmados = new Label();
            this.lblRevertidos = new Label();
            this.lblPendientes = new Label();
            this.lblEspera = new Label();
            this.pnlLog = new Panel();
            this.lblActividad = new Label();
            this.txtLog = new RichTextBox();
            this.tabs = new TabControl();
            this.tabCaja = new TabPage();
            this.tabPagos = new TabPage();
            this.tabPendientes = new TabPage();
            this.tabHistorial = new TabPage();

            // Caja
            this.pnlNuevoCobro = new Panel();
            this.lblNuevoCobro = new Label();
            this.chkInternet = new CheckBox();
            this.lblEstadoConexion = new Label();
            this.lblAyudaInternet = new Label();
            this.lblId = new Label();
            this.txtPagador = new TextBox();
            this.lblImporte = new Label();
            this.nudImporte = new NumericUpDown();
            this.lblForma = new Label();
            this.cmbMedio = new ComboBox();
            this.lblCodigoAuto = new Label();
            this.btnAgregar = new Button();
            this.pnlSolicitudes = new Panel();
            this.lblSolicitudes = new Label();
            this.dgvCola = new DataGridView();
            this.pnlBotonesCola = new Panel();
            this.btnAtenderSiguiente = new Button();
            this.btnAtenderTodo = new Button();
            this.btnCancelar = new Button();

            // Pagos y consultas
            this.pnlConsulta = new Panel();
            this.lblConsultaTitulo = new Label();
            this.lblCodigo = new Label();
            this.txtCodigo = new TextBox();
            this.lblAyudaConsulta = new Label();
            this.btnConsultar = new Button();
            this.btnRevertir = new Button();
            this.lblResultadoConsulta = new Label();
            this.txtResultadoConsulta = new TextBox();
            this.pnlPila = new Panel();
            this.lblPilaTitulo = new Label();
            this.dgvPila = new DataGridView();

            // Pagos pendientes
            this.lblPendTitulo = new Label();
            this.dgvPendientes = new DataGridView();
            this.pnlBotonesPend = new Panel();
            this.btnReintentar = new Button();

            // Historial
            this.pnlHistTop = new Panel();
            this.lblHistTitulo = new Label();
            this.rbReciente = new RadioButton();
            this.rbCronologico = new RadioButton();
            this.dgvHistorial = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.nudImporte)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCola)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPila)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendientes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).BeginInit();
            this.SuspendLayout();

            // ---------- Encabezado ----------
            this.pnlEncabezado.Dock = DockStyle.Top;
            this.pnlEncabezado.Height = 68;

            this.pnlFranja.Dock = DockStyle.Top;
            this.pnlFranja.Height = 3;

            // ---------- Barra de resumen ----------
            this.pnlStats.Dock = DockStyle.Top;
            this.pnlStats.Height = 42;
            this.pnlStats.Padding = new Padding(16, 11, 0, 0);
            this.pnlStats.WrapContents = false;
            this.pnlStats.FlowDirection = FlowDirection.LeftToRight;
            this.lblPagos.Text = "Pagos: 0   |";
            this.lblPorAtender.Text = "Por atender: 0   |";
            this.lblConfirmados.Text = "Confirmados: 0   |";
            this.lblRevertidos.Text = "Revertidos: 0   |";
            this.lblPendientes.Text = "Pendientes: 0   |";
            this.lblEspera.Text = "Espera prom.: 0.0 s";
            this.lblPagos.AutoSize = true;
            this.lblPagos.Margin = new Padding(0, 0, 10, 0);
            this.pnlStats.Controls.Add(this.lblPagos);
            this.lblPorAtender.AutoSize = true;
            this.lblPorAtender.Margin = new Padding(0, 0, 10, 0);
            this.pnlStats.Controls.Add(this.lblPorAtender);
            this.lblConfirmados.AutoSize = true;
            this.lblConfirmados.Margin = new Padding(0, 0, 10, 0);
            this.pnlStats.Controls.Add(this.lblConfirmados);
            this.lblRevertidos.AutoSize = true;
            this.lblRevertidos.Margin = new Padding(0, 0, 10, 0);
            this.pnlStats.Controls.Add(this.lblRevertidos);
            this.lblPendientes.AutoSize = true;
            this.lblPendientes.Margin = new Padding(0, 0, 10, 0);
            this.pnlStats.Controls.Add(this.lblPendientes);
            this.lblEspera.AutoSize = true;
            this.lblEspera.Margin = new Padding(0, 0, 10, 0);
            this.pnlStats.Controls.Add(this.lblEspera);

            // ---------- Actividad reciente ----------
            this.pnlLog.Dock = DockStyle.Bottom;
            this.pnlLog.Height = 150;
            this.pnlLog.Padding = new Padding(16, 8, 16, 10);
            this.lblActividad.Text = "Actividad reciente";
            this.lblActividad.Dock = DockStyle.Top;
            this.lblActividad.Height = 28;
            this.txtLog.Dock = DockStyle.Fill;
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = RichTextBoxScrollBars.Vertical;
            // El control Fill se agrega primero y el Top después, para que el docking resulte correcto.
            this.pnlLog.Controls.Add(this.txtLog);
            this.pnlLog.Controls.Add(this.lblActividad);

            // ---------- Pestaña CAJA ----------
            this.pnlNuevoCobro.Dock = DockStyle.Left;
            this.pnlNuevoCobro.Width = 340;
            this.pnlNuevoCobro.AutoScroll = true;

            this.lblNuevoCobro.Text = "Nuevo cobro";
            this.lblNuevoCobro.Location = new Point(16, 14);
            this.lblNuevoCobro.AutoSize = true;

            this.chkInternet.Text = "Internet disponible para pagos digitales (simulación)";
            this.chkInternet.Location = new Point(16, 52);
            this.chkInternet.Size = new Size(300, 40);
            this.chkInternet.AutoSize = false;
            this.chkInternet.Checked = true;
            this.chkInternet.CheckedChanged += new System.EventHandler(this.chkInternet_CheckedChanged);

            this.lblEstadoConexion.Text = "Estado: CONECTADO (simulación)";
            this.lblEstadoConexion.Location = new Point(16, 96);
            this.lblEstadoConexion.AutoSize = true;

            this.lblAyudaInternet.Text = "Desmarca para simular una falla de internet en pagos digitales.";
            this.lblAyudaInternet.Location = new Point(16, 120);
            this.lblAyudaInternet.Size = new Size(300, 32);

            this.lblId.Text = "Identificación del cliente";
            this.lblId.Location = new Point(16, 160);
            this.lblId.AutoSize = true;
            this.txtPagador.Location = new Point(16, 180);
            this.txtPagador.Size = new Size(300, 23);
            this.txtPagador.Text = "912345678";

            this.lblImporte.Text = "Importe (S/)";
            this.lblImporte.Location = new Point(16, 216);
            this.lblImporte.AutoSize = true;
            this.nudImporte.Location = new Point(16, 236);
            this.nudImporte.Size = new Size(300, 23);
            this.nudImporte.DecimalPlaces = 2;
            this.nudImporte.Minimum = 0;
            this.nudImporte.Maximum = 100000;
            this.nudImporte.Value = 100;

            this.lblForma.Text = "Forma de pago";
            this.lblForma.Location = new Point(16, 272);
            this.lblForma.AutoSize = true;
            this.cmbMedio.Location = new Point(16, 292);
            this.cmbMedio.Size = new Size(300, 23);
            this.cmbMedio.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbMedio.Items.AddRange(new object[] { "Efectivo", "Yape", "Plin", "SIP", "Tarjeta" });

            this.lblCodigoAuto.Text = "Los códigos se generan automáticamente.";
            this.lblCodigoAuto.Location = new Point(16, 328);
            this.lblCodigoAuto.AutoSize = true;

            this.btnAgregar.Text = "Agregar a atención";
            this.btnAgregar.Location = new Point(16, 358);
            this.btnAgregar.Size = new Size(300, 42);
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);

            this.pnlNuevoCobro.Controls.Add(this.lblNuevoCobro);
            this.pnlNuevoCobro.Controls.Add(this.chkInternet);
            this.pnlNuevoCobro.Controls.Add(this.lblEstadoConexion);
            this.pnlNuevoCobro.Controls.Add(this.lblAyudaInternet);
            this.pnlNuevoCobro.Controls.Add(this.lblId);
            this.pnlNuevoCobro.Controls.Add(this.txtPagador);
            this.pnlNuevoCobro.Controls.Add(this.lblImporte);
            this.pnlNuevoCobro.Controls.Add(this.nudImporte);
            this.pnlNuevoCobro.Controls.Add(this.lblForma);
            this.pnlNuevoCobro.Controls.Add(this.cmbMedio);
            this.pnlNuevoCobro.Controls.Add(this.lblCodigoAuto);
            this.pnlNuevoCobro.Controls.Add(this.btnAgregar);

            this.pnlSolicitudes.Dock = DockStyle.Fill;
            this.pnlSolicitudes.Padding = new Padding(12);
            this.lblSolicitudes.Text = "Solicitudes por atender";
            this.lblSolicitudes.Dock = DockStyle.Top;
            this.lblSolicitudes.Height = 34;
            this.pnlBotonesCola.Dock = DockStyle.Bottom;
            this.pnlBotonesCola.Height = 58;
            this.btnAtenderSiguiente.Text = "Atender siguiente";
            this.btnAtenderSiguiente.Location = new Point(0, 12);
            this.btnAtenderSiguiente.Size = new Size(160, 38);
            this.btnAtenderSiguiente.Click += new System.EventHandler(this.btnAtenderSiguiente_Click);
            this.btnAtenderTodo.Text = "Atender todo";
            this.btnAtenderTodo.Location = new Point(170, 12);
            this.btnAtenderTodo.Size = new Size(130, 38);
            this.btnAtenderTodo.Click += new System.EventHandler(this.btnAtenderTodo_Click);
            this.btnCancelar.Text = "Cancelar seleccionada";
            this.btnCancelar.Location = new Point(310, 12);
            this.btnCancelar.Size = new Size(190, 38);
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            this.pnlBotonesCola.Controls.Add(this.btnAtenderSiguiente);
            this.pnlBotonesCola.Controls.Add(this.btnAtenderTodo);
            this.pnlBotonesCola.Controls.Add(this.btnCancelar);
            this.dgvCola.Dock = DockStyle.Fill;
            this.pnlSolicitudes.Controls.Add(this.dgvCola);
            this.pnlSolicitudes.Controls.Add(this.pnlBotonesCola);
            this.pnlSolicitudes.Controls.Add(this.lblSolicitudes);

            this.tabCaja.Text = "Caja";
            this.tabCaja.Controls.Add(this.pnlSolicitudes);
            this.tabCaja.Controls.Add(this.pnlNuevoCobro);

            // ---------- Pestaña PAGOS Y CONSULTAS ----------
            this.pnlConsulta.Dock = DockStyle.Left;
            this.pnlConsulta.Width = 340;
            this.pnlConsulta.AutoScroll = true;
            this.lblConsultaTitulo.Text = "Consultar o revertir";
            this.lblConsultaTitulo.Location = new Point(16, 14);
            this.lblConsultaTitulo.AutoSize = true;
            this.lblCodigo.Text = "Código de la operación";
            this.lblCodigo.Location = new Point(16, 58);
            this.lblCodigo.AutoSize = true;
            this.txtCodigo.Location = new Point(16, 78);
            this.txtCodigo.Size = new Size(300, 23);
            this.txtCodigo.TextChanged += new System.EventHandler(this.txtCodigo_TextChanged);
            this.lblAyudaConsulta.Text = "Consultar muestra el pago aquí, sin pasar por Caja. Revertir envía una solicitud a Caja y solo acepta el último abono completado.";
            this.lblAyudaConsulta.Location = new Point(16, 112);
            this.lblAyudaConsulta.Size = new Size(300, 62);
            this.btnConsultar.Text = "Consultar operación";
            this.btnConsultar.Location = new Point(16, 184);
            this.btnConsultar.Size = new Size(300, 40);
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            this.btnRevertir.Text = "Revertir último abono";
            this.btnRevertir.Location = new Point(16, 232);
            this.btnRevertir.Size = new Size(300, 40);
            this.btnRevertir.Click += new System.EventHandler(this.btnRevertir_Click);
            this.lblResultadoConsulta.Text = "Resultado de la consulta";
            this.lblResultadoConsulta.Location = new Point(16, 280);
            this.lblResultadoConsulta.AutoSize = true;
            this.txtResultadoConsulta.Location = new Point(16, 300);
            this.txtResultadoConsulta.Size = new Size(300, 126);
            this.txtResultadoConsulta.Multiline = true;
            this.txtResultadoConsulta.ReadOnly = true;
            this.txtResultadoConsulta.ScrollBars = ScrollBars.Vertical;
            this.pnlConsulta.Controls.Add(this.lblConsultaTitulo);
            this.pnlConsulta.Controls.Add(this.lblCodigo);
            this.pnlConsulta.Controls.Add(this.txtCodigo);
            this.pnlConsulta.Controls.Add(this.lblAyudaConsulta);
            this.pnlConsulta.Controls.Add(this.btnConsultar);
            this.pnlConsulta.Controls.Add(this.btnRevertir);
            this.pnlConsulta.Controls.Add(this.lblResultadoConsulta);
            this.pnlConsulta.Controls.Add(this.txtResultadoConsulta);

            this.pnlPila.Dock = DockStyle.Fill;
            this.pnlPila.Padding = new Padding(12);
            this.lblPilaTitulo.Text = "Abonos completados (pila: el último arriba)";
            this.lblPilaTitulo.Dock = DockStyle.Top;
            this.lblPilaTitulo.Height = 34;
            this.dgvPila.Dock = DockStyle.Fill;
            this.pnlPila.Controls.Add(this.dgvPila);
            this.pnlPila.Controls.Add(this.lblPilaTitulo);

            this.tabPagos.Text = "Pagos y consultas";
            this.tabPagos.Controls.Add(this.pnlPila);
            this.tabPagos.Controls.Add(this.pnlConsulta);

            // ---------- Pestaña PAGOS PENDIENTES ----------
            this.lblPendTitulo.Text = "Pagos digitales sin conexión (lista circular, máximo 3 reintentos)";
            this.lblPendTitulo.Dock = DockStyle.Top;
            this.lblPendTitulo.Height = 34;
            this.dgvPendientes.Dock = DockStyle.Fill;
            this.pnlBotonesPend.Dock = DockStyle.Bottom;
            this.pnlBotonesPend.Height = 58;
            this.btnReintentar.Text = "Reintentar pendientes (una vuelta)";
            this.btnReintentar.Location = new Point(0, 12);
            this.btnReintentar.Size = new Size(260, 38);
            this.btnReintentar.Click += new System.EventHandler(this.btnReintentar_Click);
            this.pnlBotonesPend.Controls.Add(this.btnReintentar);

            this.tabPendientes.Text = "Pagos pendientes";
            this.tabPendientes.Padding = new Padding(12);
            this.tabPendientes.Controls.Add(this.dgvPendientes);
            this.tabPendientes.Controls.Add(this.pnlBotonesPend);
            this.tabPendientes.Controls.Add(this.lblPendTitulo);

            // ---------- Pestaña HISTORIAL ----------
            this.pnlHistTop.Dock = DockStyle.Top;
            this.pnlHistTop.Height = 66;
            this.lblHistTitulo.Text = "Historial de operaciones (lista doblemente enlazada)";
            this.lblHistTitulo.Location = new Point(0, 0);
            this.lblHistTitulo.AutoSize = true;
            this.rbReciente.Text = "Más reciente primero (cola a cabeza)";
            this.rbReciente.Location = new Point(0, 36);
            this.rbReciente.AutoSize = true;
            this.rbReciente.Checked = true;
            this.rbReciente.CheckedChanged += new System.EventHandler(this.rbHistorial_CheckedChanged);
            this.rbCronologico.Text = "Cronológico (cabeza a cola)";
            this.rbCronologico.Location = new Point(250, 36);
            this.rbCronologico.AutoSize = true;
            this.rbCronologico.CheckedChanged += new System.EventHandler(this.rbHistorial_CheckedChanged);
            this.pnlHistTop.Controls.Add(this.lblHistTitulo);
            this.pnlHistTop.Controls.Add(this.rbReciente);
            this.pnlHistTop.Controls.Add(this.rbCronologico);
            this.dgvHistorial.Dock = DockStyle.Fill;

            this.tabHistorial.Text = "Historial";
            this.tabHistorial.Padding = new Padding(12);
            this.tabHistorial.Controls.Add(this.dgvHistorial);
            this.tabHistorial.Controls.Add(this.pnlHistTop);

            // ---------- Pestañas ----------
            this.tabs.Dock = DockStyle.Fill;
            this.tabs.Controls.Add(this.tabCaja);
            this.tabs.Controls.Add(this.tabPagos);
            this.tabs.Controls.Add(this.tabPendientes);
            this.tabs.Controls.Add(this.tabHistorial);

            // ---------- Formulario ----------
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1100, 720);
            this.MinimumSize = new Size(940, 640);
            // Orden de docking: lo último que se agrega se acomoda primero (queda más arriba).
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.pnlLog);
            this.Controls.Add(this.pnlStats);
            this.Controls.Add(this.pnlFranja);
            this.Controls.Add(this.pnlEncabezado);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Alexandra Oil | Gestión de cobros";
            this.Load += new System.EventHandler(this.FormPrincipal_Load);

            ((System.ComponentModel.ISupportInitialize)(this.nudImporte)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCola)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPila)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendientes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).EndInit();
            this.ResumeLayout(false);
        }

        private EncabezadoPanel pnlEncabezado;
        private Panel pnlFranja;
        private FlowLayoutPanel pnlStats;
        private Label lblPagos;
        private Label lblPorAtender;
        private Label lblConfirmados;
        private Label lblRevertidos;
        private Label lblPendientes;
        private Label lblEspera;
        private Panel pnlLog;
        private Label lblActividad;
        private RichTextBox txtLog;
        private TabControl tabs;
        private TabPage tabCaja;
        private TabPage tabPagos;
        private TabPage tabPendientes;
        private TabPage tabHistorial;

        private Panel pnlNuevoCobro;
        private Label lblNuevoCobro;
        private CheckBox chkInternet;
        private Label lblEstadoConexion;
        private Label lblAyudaInternet;
        private Label lblId;
        private TextBox txtPagador;
        private Label lblImporte;
        private NumericUpDown nudImporte;
        private Label lblForma;
        private ComboBox cmbMedio;
        private Label lblCodigoAuto;
        private Button btnAgregar;
        private Panel pnlSolicitudes;
        private Label lblSolicitudes;
        private DataGridView dgvCola;
        private Panel pnlBotonesCola;
        private Button btnAtenderSiguiente;
        private Button btnAtenderTodo;
        private Button btnCancelar;

        private Panel pnlConsulta;
        private Label lblConsultaTitulo;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblAyudaConsulta;
        private Button btnConsultar;
        private Button btnRevertir;
        private Label lblResultadoConsulta;
        private TextBox txtResultadoConsulta;
        private Panel pnlPila;
        private Label lblPilaTitulo;
        private DataGridView dgvPila;

        private Label lblPendTitulo;
        private DataGridView dgvPendientes;
        private Panel pnlBotonesPend;
        private Button btnReintentar;

        private Panel pnlHistTop;
        private Label lblHistTitulo;
        private RadioButton rbReciente;
        private RadioButton rbCronologico;
        private DataGridView dgvHistorial;
    }
}
