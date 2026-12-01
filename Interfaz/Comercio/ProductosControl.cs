using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilleteraMovil
{
    internal sealed class ProductosControl : UserControl, IModuloComercio
    {
        private readonly ProcesadorTransacciones servicio;
        private readonly DataGridView tabla = UiComercio.Tabla();
        private readonly TextBox codigo = new TextBox { Width = 120 };
        private readonly TextBox nombre = new TextBox { Width = 190 };
        private readonly TextBox marca = new TextBox { Width = 110 };
        private readonly TextBox categoria = new TextBox { Width = 110 };
        private readonly NumericUpDown precio = UiComercio.Numero(100000, true);
        private readonly NumericUpDown stock = UiComercio.Numero();
        private readonly NumericUpDown minimo = UiComercio.Numero();
        private bool cargando;
        private bool enlacePendiente;
        internal ProductosControl(ProcesadorTransacciones servicio, bool administrador)
        {
            this.servicio = servicio; Dock = DockStyle.Fill; BackColor = Color.White;
            var barra = UiComercio.Barra(190);
            UiComercio.Campo(barra, "Código único", codigo); UiComercio.Campo(barra, "Nombre", nombre);
            UiComercio.Campo(barra, "Marca", marca); UiComercio.Campo(barra, "Categoría", categoria);
            UiComercio.Campo(barra, "Precio venta", precio); UiComercio.Campo(barra, "Stock inicial", stock);
            UiComercio.Campo(barra, "Stock mínimo", minimo);
            barra.Controls.Add(UiComercio.Boton("Registrar", () =>
            { servicio.RegistrarProducto(codigo.Text, nombre.Text, marca.Text, categoria.Text, precio.Value,
                (int)stock.Value, (int)minimo.Value); Actualizar(); }));
            if (administrador)
            {
                barra.Controls.Add(UiComercio.Boton("Editar seleccionada", () =>
                {
                    if (!UiComercio.TieneSeleccion(tabla) || tabla.SelectedRows[0].DataBoundItem is not ProductoVista p)
                        throw new InvalidOperationException("Selecciona un producto.");
                    servicio.EditarProducto(p.Codigo, nombre.Text, precio.Value, p.Activo); Actualizar();
                }));
                barra.Controls.Add(UiComercio.Boton("Activar / desactivar", () =>
                {
                    if (!UiComercio.TieneSeleccion(tabla) || tabla.SelectedRows[0].DataBoundItem is not ProductoVista p)
                        throw new InvalidOperationException("Selecciona un producto.");
                    servicio.EditarProducto(p.Codigo, p.Nombre, p.Precio, !p.Activo); Actualizar();
                }));
            }
            barra.Controls.Add(UiComercio.Boton("Actualizar listado", Actualizar));
            void RellenarSeleccion()
            {
                if (!cargando && !enlacePendiente && tabla.Focused && UiComercio.TieneSeleccion(tabla) &&
                    tabla.SelectedRows[0].DataBoundItem is ProductoVista p)
                { codigo.Text = p.Codigo; nombre.Text = p.Nombre; marca.Text = p.Marca;
                  categoria.Text = p.Categoria; precio.Value = Math.Min(precio.Maximum, p.Precio); }
            }
            tabla.SelectionChanged += (_, _) => RellenarSeleccion();
            tabla.CellClick += (_, e) => { if (e.RowIndex >= 0) RellenarSeleccion(); };
            tabla.KeyUp += (_, _) =>
            {
                if (tabla.SelectedRows.Count == 1 && tabla.SelectedRows[0].Index >= 0) RellenarSeleccion();
            };
            tabla.DataBindingComplete += (_, _) => enlacePendiente = false;
            Controls.Add(tabla); Controls.Add(barra); Controls.Add(UiComercio.Titulo("Productos · código estable; stock se ajusta en Inventario"));
            Actualizar();
        }
        public void Actualizar()
        {
            cargando = true; enlacePendiente = true;
            try { UiComercio.Cargar(tabla, servicio.Productos()); }
            finally { cargando = false; }
        }
    }
}
