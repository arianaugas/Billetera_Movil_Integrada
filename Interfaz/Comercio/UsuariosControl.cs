using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilleteraMovil
{
    internal sealed class UsuariosControl : UserControl, IModuloComercio
    {
        private readonly ProcesadorTransacciones servicio;
        private readonly DataGridView tabla = UiComercio.Tabla();
        internal UsuariosControl(ProcesadorTransacciones servicio)
        {
            this.servicio = servicio; Dock = DockStyle.Fill; BackColor = Color.White;
            var nombre = new TextBox { Width = 180 }; var login = new TextBox { Width = 130 };
            var password = new TextBox { Width = 150, UseSystemPasswordChar = true };
            var rol = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            rol.Items.AddRange(new object[] { "Administrador", "Ventas", "Almacen" }); rol.SelectedIndex = 1;
            var barra = UiComercio.Barra();
            UiComercio.Campo(barra, "Nombre", nombre); UiComercio.Campo(barra, "Usuario único", login);
            UiComercio.Campo(barra, "Contraseña (8+)", password); UiComercio.Campo(barra, "Rol", rol);
            barra.Controls.Add(UiComercio.Boton("Crear usuario", () =>
            { servicio.CrearUsuario(nombre.Text, login.Text, password.Text, rol.Text); password.Clear(); Actualizar(); }));
            barra.Controls.Add(UiComercio.Boton("Activar / desactivar", () =>
            {
                if (!UiComercio.TieneSeleccion(tabla) || tabla.SelectedRows[0].DataBoundItem is not UsuarioVista u)
                    throw new InvalidOperationException("Selecciona un usuario.");
                servicio.ActivarUsuario(u.Id, !u.Activo); Actualizar();
            }));
            Controls.Add(tabla); Controls.Add(barra); Controls.Add(UiComercio.Titulo("Usuarios · acceso administrativo"));
            Actualizar();
        }
        public void Actualizar() => UiComercio.Cargar(tabla, servicio.Usuarios());
    }
}
