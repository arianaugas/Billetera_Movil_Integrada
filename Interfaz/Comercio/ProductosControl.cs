using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilleteraMovil
{
    internal sealed class ProductosControl : UserControl, IModuloComercio
    {
        private readonly ProcesadorTransacciones servicio;
        private readonly DataGridView tabla = UiComercio.Tabla();
        private readonly TextBox codigo = new TextBox { Width = 150, ReadOnly = true, Text = "Automático" };
        private readonly TextBox nombre = new TextBox { Width = 190 };
        private readonly TextBox marca = new TextBox { Width = 110 };
        private readonly TextBox categoria = new TextBox { Width = 110 };
        private readonly NumericUpDown precio = UiComercio.Numero(100000, true);
        private readonly NumericUpDown stock = UiComercio.Numero();
        private readonly NumericUpDown minimo = UiComercio.Numero();
        private readonly bool administrador;
        private ProductoVista? seleccionado;
        private Button registrar = null!;
        private Button? editar;
        private Button? activar;
        private Label etiquetaStock = null!;
        private bool cargando;
        private bool enlacePendiente;
        internal ProductosControl(ProcesadorTransacciones servicio, bool administrador)
        {
            this.servicio = servicio; this.administrador = administrador;
            Dock = DockStyle.Fill; BackColor = Color.White;
            var barra = UiComercio.Barra(190);
            UiComercio.Campo(barra, "Código automático", codigo); UiComercio.Campo(barra, "Nombre", nombre);
            UiComercio.Campo(barra, "Marca", marca); UiComercio.Campo(barra, "Categoría", categoria);
            UiComercio.Campo(barra, "Precio venta", precio); UiComercio.Campo(barra, "Stock inicial", stock);
            etiquetaStock = (Label)stock.Parent!.Controls[0];
            UiComercio.Campo(barra, "Stock mínimo", minimo);
            registrar = UiComercio.Boton("Registrar", () =>
            {
                if (seleccionado != null) throw new InvalidOperationException("Pulsa «Salir de edición» para registrar otro producto.");
                codigo.Text = servicio.RegistrarProductoCompletoAutomatico(nombre.Text, marca.Text, categoria.Text, precio.Value,
                    (int)stock.Value, (int)minimo.Value);
                Actualizar();
            });
            barra.Controls.Add(registrar);
            if (administrador)
            {
                editar = UiComercio.Boton("Editar seleccionada", () =>
                {
                    if (seleccionado is not ProductoVista p)
                        throw new InvalidOperationException("Selecciona un producto.");
                    servicio.EditarProducto(p.Codigo, nombre.Text, marca.Text, categoria.Text, precio.Value, (int)minimo.Value);
                    Actualizar();
                });
                editar.Enabled = false; barra.Controls.Add(editar);
            }
            barra.Controls.Add(UiComercio.Boton("Salir de edición", SalirDeEdicion));
            if (administrador)
            {
                activar = UiComercio.Boton("Activar / desactivar", () =>
                {
                    if (seleccionado is not ProductoVista p)
                        throw new InvalidOperationException("Selecciona un producto.");
                    servicio.EditarProducto(p.Codigo, p.Nombre, p.Precio, !p.Activo); Actualizar();
                });
                activar.Enabled = false; barra.Controls.Add(activar);
            }
            barra.Controls.Add(UiComercio.Boton("Actualizar listado", Actualizar));
            void RellenarSeleccion()
            {
                if (!cargando && !enlacePendiente && tabla.Focused && UiComercio.TieneSeleccion(tabla) &&
                    tabla.SelectedRows[0].DataBoundItem is ProductoVista p && seleccionado?.Codigo != p.Codigo)
                    CargarEdicion(p);
            }
            tabla.SelectionChanged += (_, _) => RellenarSeleccion();
            tabla.CellClick += (_, e) => { if (e.RowIndex >= 0) RellenarSeleccion(); };
            tabla.KeyUp += (_, _) =>
            {
                if (tabla.SelectedRows.Count == 1 && tabla.SelectedRows[0].Index >= 0) RellenarSeleccion();
            };
            tabla.DataBindingComplete += (_, _) => enlacePendiente = false;
            Controls.Add(tabla); Controls.Add(barra); Controls.Add(UiComercio.Titulo("Productos · registro y edición; existencias en Inventario"));
            Actualizar();
        }
        public void Actualizar()
        {
            cargando = true; enlacePendiente = true;
            try
            {
                string? codigoSeleccionado = seleccionado?.Codigo;
                UiComercio.Cargar(tabla, servicio.Productos());
                if (codigoSeleccionado != null)
                {
                    bool encontrado = false;
                    foreach (DataGridViewRow fila in tabla.Rows)
                        if (fila.DataBoundItem is ProductoVista p && p.Codigo == codigoSeleccionado)
                        {
                            CargarEdicion(p); tabla.CurrentCell = fila.Cells[0]; fila.Selected = true;
                            encontrado = true; break;
                        }
                    if (!encontrado) SalirDeEdicion();
                }
            }
            finally { cargando = false; }
        }
        private void CargarEdicion(ProductoVista p)
        {
            seleccionado = p; codigo.Text = p.Codigo;
            nombre.Text = p.Nombre; marca.Text = p.Marca; categoria.Text = p.Categoria;
            // La API permite valores mayores que los máximos iniciales del formulario: no recortarlos.
            precio.Maximum = Math.Max(precio.Maximum, p.Precio); precio.Value = p.Precio;
            stock.Maximum = Math.Max(stock.Maximum, p.Stock); stock.Value = p.Stock;
            minimo.Maximum = Math.Max(minimo.Maximum, p.Minimo); minimo.Value = p.Minimo;
            etiquetaStock.Text = "Stock actual";
            stock.Enabled = false; registrar.Enabled = false;
            nombre.ReadOnly = marca.ReadOnly = categoria.ReadOnly = !administrador;
            precio.Enabled = minimo.Enabled = administrador;
            if (editar != null) editar.Enabled = true;
            if (activar != null) activar.Enabled = true;
        }
        private void SalirDeEdicion()
        {
            bool anterior = cargando; cargando = true;
            try
            {
                seleccionado = null; tabla.ClearSelection(); tabla.CurrentCell = null;
                codigo.Text = "Automático"; nombre.Clear(); marca.Clear(); categoria.Clear();
                precio.Value = stock.Value = minimo.Value = 0;
                etiquetaStock.Text = "Stock inicial";
                nombre.ReadOnly = marca.ReadOnly = categoria.ReadOnly = false;
                precio.Enabled = stock.Enabled = minimo.Enabled = registrar.Enabled = true;
                if (editar != null) editar.Enabled = false;
                if (activar != null) activar.Enabled = false;
            }
            finally { cargando = anterior; }
        }
    }
}
