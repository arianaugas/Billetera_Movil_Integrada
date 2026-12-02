using System;
using System.Drawing;
using System.Windows.Forms;
using Desafio_Estructura;

namespace BilleteraMovil
{
    public sealed class FormSistema : Form
    {
        private readonly ProcesadorTransacciones servicio;
        private readonly SesionUsuario sesion;
        private readonly Panel contenido = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        private FormPrincipal? caja;
        private ProductosControl? productos;
        private InventarioControl? inventario;
        private UsuariosControl? usuarios;
        private DashboardControl? dashboard;
        private RedAgenciasControl? red;
        public FormSistema(AplicacionBilletera app, SesionUsuario sesion)
        {
            app.Usuarios.Exigir(sesion, RolUsuario.Administrador, RolUsuario.Ventas, RolUsuario.Almacen);
            this.sesion = sesion; servicio = new ProcesadorTransacciones(app, sesion);
            Text = "Billetera integrada | " + sesion.Usuario.Nombre;
            Size area = Screen.PrimaryScreen?.WorkingArea.Size ?? new Size(1440, 900);
            ClientSize = new Size(Math.Max(1000, Math.Min(1400, area.Width - 40)),
                Math.Max(650, Math.Min(850, area.Height - 80)));
            MinimumSize = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen; Font = new Font("Segoe UI", 9);
            var menu = new FlowLayoutPanel { Dock = DockStyle.Left, Width = 205, FlowDirection = FlowDirection.TopDown,
                WrapContents = false, AutoScroll = true, Padding = new Padding(10, 24, 10, 10), BackColor = Paleta.AzulOscuro };
            menu.Controls.Add(new Label { Text = "MENÚ PRINCIPAL", ForeColor = Color.White, AutoSize = true });
            string[] modulos = sesion.Usuario.Rol switch
            {
                RolUsuario.Administrador => new[] { "Dashboard", "Usuarios", "Productos", "Inventario",
                    "Caja", "Pagos y consultas", "Pagos pendientes", "Historial", "Red de agencias" },
                RolUsuario.Ventas => new[] { "Caja", "Pagos y consultas", "Pagos pendientes", "Historial" },
                _ => new[] { "Productos", "Inventario" }
            };
            foreach (string modulo in modulos)
            {
                string nombre = modulo;
                var boton = UiComercio.Boton(nombre, () => Mostrar(nombre)); boton.Width = 180;
                menu.Controls.Add(boton);
            }
            var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, FlowDirection = FlowDirection.RightToLeft, BackColor = Paleta.AzulClaro };
            barra.Controls.Add(UiComercio.Boton("Cerrar sesión", Close));
            barra.Controls.Add(new Label { Text = sesion.Usuario.Nombre + " · " + sesion.Usuario.Rol + " · DATOS EN MEMORIA",
                AutoSize = true, Margin = new Padding(15, 12, 15, 0), ForeColor = Paleta.AzulOscuro });
            Controls.Add(contenido); Controls.Add(menu); Controls.Add(barra);
            Controls.Add(new EncabezadoPanel { Dock = DockStyle.Top, Height = 68 });
            Mostrar(modulos[0]);
        }
        private void Mostrar(string modulo)
        {
            Control control;
            bool admin = sesion.Usuario.Rol == RolUsuario.Administrador;
            switch (modulo)
            {
                case "Caja":
                case "Pagos y consultas":
                case "Pagos pendientes":
                case "Historial":
                    if (sesion.Usuario.Rol != RolUsuario.Administrador && sesion.Usuario.Rol != RolUsuario.Ventas)
                        throw new InvalidOperationException("Acceso restringido.");
                    caja ??= new FormPrincipal(servicio);
                    if (caja.TopLevel) caja.PrepararComoModulo();
                    control = caja; break;
                case "Productos": control = productos ??= new ProductosControl(servicio, admin); break;
                case "Inventario": control = inventario ??= new InventarioControl(servicio); break;
                case "Usuarios":
                    if (!admin) throw new InvalidOperationException("Acceso restringido.");
                    control = usuarios ??= new UsuariosControl(servicio); break;
                case "Dashboard":
                    if (!admin) throw new InvalidOperationException("Acceso restringido.");
                    control = dashboard ??= new DashboardControl(servicio); break;
                case "Red de agencias":
                    if (!admin) throw new InvalidOperationException("Acceso restringido.");
                    control = red ??= new RedAgenciasControl(servicio); break;
                default: throw new ArgumentException("Apartado desconocido.");
            }
            bool mismoContenido = control.Parent == contenido;
            if (!mismoContenido) { contenido.Controls.Clear(); contenido.Controls.Add(control); }
            control.Dock = DockStyle.Fill;
            if (control is Form form) form.Show();
            if (control is IModuloComercio moduloComercio) moduloComercio.Actualizar();
            if (control is FormPrincipal principal)
            {
                // Cambiar de sección no reconstruye formularios ni refresca el estado innecesariamente.
                principal.SeleccionarSeccion(modulo);
                if (!mismoContenido) principal.ActualizarModulo();
            }
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) { caja?.Dispose(); productos?.Dispose(); inventario?.Dispose(); usuarios?.Dispose(); dashboard?.Dispose(); red?.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
