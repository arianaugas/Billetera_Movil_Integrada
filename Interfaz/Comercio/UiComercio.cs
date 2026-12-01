using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BilleteraMovil
{
    internal interface IModuloComercio { void Actualizar(); }
    internal static class UiComercio
    {
        internal static bool TieneSeleccion(DataGridView tabla) =>
            tabla.SelectedRows.Count == 1 && tabla.SelectedRows[0].Index >= 0;
        internal static Button Boton(string texto, Action accion)
        {
            var b = new Button { Text = texto, AutoSize = true, Height = 36, MinimumSize = new Size(110, 36),
                FlatStyle = FlatStyle.Flat, BackColor = Paleta.Azul, ForeColor = Color.White, Margin = new Padding(5) };
            b.Click += (_, _) => Ejecutar(accion); return b;
        }
        internal static void Ejecutar(Action accion)
        {
            try { accion(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Billetera integrada", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        internal static DataGridView Tabla()
        {
            var t = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, RowHeadersVisible = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None, ColumnHeadersHeight = 36 };
            t.EnableHeadersVisualStyles = false; t.ColumnHeadersDefaultCellStyle.BackColor = Paleta.AzulClaro;
            t.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.AzulOscuro;
            t.ColumnHeadersDefaultCellStyle.SelectionBackColor = Paleta.AzulClaro;
            t.ColumnHeadersDefaultCellStyle.SelectionForeColor = Paleta.AzulOscuro;
            t.DefaultCellStyle.BackColor = Color.White;
            t.DefaultCellStyle.ForeColor = Paleta.Texto;
            t.DefaultCellStyle.SelectionBackColor = Paleta.AzulClaro;
            t.DefaultCellStyle.SelectionForeColor = Paleta.AzulOscuro;
            t.DataBindingComplete += (_, _) => LimpiarSeleccion(t);
            return t;
        }
        private static void LimpiarSeleccion(DataGridView tabla)
        {
            tabla.ClearSelection();
            tabla.CurrentCell = null;
        }
        internal static void Cargar<T>(DataGridView tabla, IList<T> datos)
        {
            tabla.DataSource = null; tabla.DataSource = datos; LimpiarSeleccion(tabla);
        }
        internal static FlowLayoutPanel Barra(int alto = 150) => new FlowLayoutPanel
        { Dock = DockStyle.Top, Height = alto, AutoScroll = true, WrapContents = true, Padding = new Padding(10), BackColor = Color.White };
        internal static void Campo(FlowLayoutPanel barra, string nombre, Control control)
        {
            var grupo = new FlowLayoutPanel { Width = Math.Max(control.Width + 8, 100), Height = 65,
                FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Color.White };
            grupo.Controls.Add(new Label { Text = nombre, AutoSize = true, ForeColor = Paleta.AzulOscuro });
            grupo.Controls.Add(control); barra.Controls.Add(grupo);
        }
        internal static NumericUpDown Numero(decimal maximo = 1000000, bool decimales = false) =>
            new NumericUpDown { Width = 100, Maximum = maximo, Minimum = 0, DecimalPlaces = decimales ? 2 : 0 };
        internal static Label Titulo(string texto) => new Label
        { Text = texto, Dock = DockStyle.Top, Height = 44, Font = new Font("Segoe UI", 16, FontStyle.Bold),
          ForeColor = Paleta.AzulOscuro, BackColor = Color.White, Padding = new Padding(12, 7, 0, 0) };
    }
}
