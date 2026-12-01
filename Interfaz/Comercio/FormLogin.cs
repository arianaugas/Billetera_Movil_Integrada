using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Desafio_Estructura;

namespace BilleteraMovil
{
    public sealed class FormLogin : Form
    {
        private readonly AplicacionBilletera aplicacion;
        private readonly TextBox usuario = new TextBox { Font = new Font("Segoe UI", 14), Dock = DockStyle.Fill };
        private readonly TextBox password = new TextBox { Font = new Font("Segoe UI", 14), Dock = DockStyle.Fill, UseSystemPasswordChar = true };
        private readonly Label mensaje = new Label { AutoSize = true, ForeColor = Paleta.Rojo };
        private readonly CheckBox mostrar = new CheckBox { Text = "Mostrar contraseña", AutoSize = true };
        public FormLogin(AplicacionBilletera aplicacion)
        {
            this.aplicacion = aplicacion;
            Text = "Billetera integrada | Alexandra Oil";
            Size area = Screen.PrimaryScreen?.WorkingArea.Size ?? new Size(1440, 900);
            ClientSize = new Size(Math.Max(960, Math.Min(1200, area.Width - 40)),
                Math.Max(610, Math.Min(800, area.Height - 80)));
            MinimumSize = new Size(1000, 650); StartPosition = FormStartPosition.CenterScreen;
            BackColor = Paleta.Blanco; Font = new Font("Segoe UI", 11);
            var lateral = new PictureBox { Dock = DockStyle.Left, Width = 430, BackColor = Paleta.Azul,
                SizeMode = PictureBoxSizeMode.Zoom };
            string imagen = Path.Combine(AppContext.BaseDirectory, "Assets", "logo2.png");
            if (File.Exists(imagen)) { using var original = Image.FromFile(imagen); lateral.Image = new Bitmap(original); }
            FormClosed += (_, _) => lateral.Image?.Dispose();
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(45), AutoScroll = true, BackColor = Paleta.AzulClaro };
            var tarjeta = new TableLayoutPanel { Dock = DockStyle.Top, Height = 570, ColumnCount = 1, RowCount = 10,
                Padding = new Padding(25), BackColor = Color.White };
            for (int i = 0; i < 10; i++) tarjeta.RowStyles.Add(new RowStyle(SizeType.Absolute, i == 0 ? 80 : 46));
            tarjeta.Controls.Add(new Label { Text = "¡Bienvenido!", AutoSize = true, Font = new Font("Segoe UI", 28, FontStyle.Bold), ForeColor = Paleta.AzulOscuro });
            tarjeta.Controls.Add(new Label { Text = "Ingresa tus credenciales para continuar.", AutoSize = true });
            tarjeta.Controls.Add(new Label { Text = "USUARIO", AutoSize = true }); tarjeta.Controls.Add(usuario);
            tarjeta.Controls.Add(new Label { Text = "CONTRASEÑA", AutoSize = true }); tarjeta.Controls.Add(password);
            mostrar.CheckedChanged += (_, _) => password.UseSystemPasswordChar = !mostrar.Checked;
            tarjeta.Controls.Add(mostrar);
            var ingresar = UiComercio.Boton("INGRESAR AL SISTEMA →", Ingresar); ingresar.Dock = DockStyle.Fill;
            ingresar.BackColor = Paleta.Rojo;
            ingresar.TextAlign = ContentAlignment.MiddleCenter;
            ingresar.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            tarjeta.Controls.Add(ingresar); tarjeta.Controls.Add(mensaje);
            tarjeta.Controls.Add(new Label { Text = "Prototipo en memoria · usuarios demo: admin, ventas, almacen", AutoSize = true });
            panel.Controls.Add(tarjeta); Controls.Add(panel); Controls.Add(lateral);
            Controls.Add(new EncabezadoPanel { Dock = DockStyle.Top, Height = 78 });
            AcceptButton = ingresar;
        }
        private void Ingresar()
        {
            SesionUsuario? sesion = aplicacion.Usuarios.Autenticar(usuario.Text, password.Text);
            if (sesion == null) { mensaje.Text = "Usuario o contraseña incorrectos."; password.Clear(); return; }
            mensaje.Text = ""; Hide();
            try { using var principal = new FormSistema(aplicacion, sesion); principal.ShowDialog(this); }
            finally { aplicacion.Usuarios.Cerrar(sesion); password.Clear(); mostrar.Checked = false; Show(); usuario.Focus(); }
        }
    }
}
