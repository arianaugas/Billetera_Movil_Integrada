using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BilleteraMovil
{
    internal sealed class InventarioControl : UserControl, IModuloComercio
    {
        private readonly ProcesadorTransacciones servicio;
        private readonly ComboBox producto = new ComboBox { Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox tipo = new ComboBox { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly NumericUpDown cantidad = UiComercio.Numero();
        private readonly DataGridView stock = UiComercio.Tabla();
        private readonly DataGridView movimientos = UiComercio.Tabla();
        internal InventarioControl(ProcesadorTransacciones servicio)
        {
            this.servicio = servicio; Dock = DockStyle.Fill; BackColor = Color.White;
            tipo.Items.AddRange(new object[] { "Entrada", "Salida" }); tipo.SelectedIndex = 0;
            cantidad.Minimum = 1; cantidad.Value = 1;
            var barra = UiComercio.Barra(90);
            UiComercio.Campo(barra, "Producto", producto); UiComercio.Campo(barra, "Movimiento", tipo);
            UiComercio.Campo(barra, "Unidades", cantidad);
            barra.Controls.Add(UiComercio.Boton("Registrar movimiento", () =>
            {
                if (producto.SelectedItem is not ProductoVista p) throw new InvalidOperationException("Selecciona un producto.");
                servicio.Movimiento(p.Codigo, tipo.SelectedIndex == 0, (int)cantidad.Value); Actualizar();
            }));
            barra.Controls.Add(UiComercio.Boton("Actualizar", Actualizar));
            var tabs = new TabControl { Dock = DockStyle.Fill };
            var a = new TabPage("Stock") { BackColor = Color.White }; a.Controls.Add(stock);
            var b = new TabPage("Movimientos") { BackColor = Color.White }; b.Controls.Add(movimientos);
            tabs.TabPages.Add(a); tabs.TabPages.Add(b);
            Controls.Add(tabs); Controls.Add(barra); Controls.Add(UiComercio.Titulo("Inventario · entradas y salidas en un único apartado"));
            Actualizar();
        }
        public void Actualizar()
        {
            var datos = servicio.Productos();
            UiComercio.Cargar(stock, datos); UiComercio.Cargar(movimientos, servicio.Movimientos());
            var activos = new List<ProductoVista>();
            foreach (var p in datos) if (p.Activo) activos.Add(p);
            producto.DataSource = activos;
        }
    }
}
