using System;
using System.Collections.Generic;

namespace Desafio_Estructura
{
    internal sealed class CambioStock
    {
        internal readonly Producto Producto;
        internal readonly int Nuevo;
        internal readonly Nodo<MovimientoInventario> Movimiento;
        internal CambioStock? Siguiente;
        internal CambioStock(Producto producto, int nuevo, MovimientoInventario movimiento)
        { Producto = producto; Nuevo = nuevo; Movimiento = new Nodo<MovimientoInventario>(movimiento); }
    }
    internal sealed class PlanStock
    {
        internal CambioStock? Primero;
        internal readonly ListaEnlazada<MovimientoInventario> Historial;
        internal PlanStock(ListaEnlazada<MovimientoInventario> historial) { Historial = historial; }
        internal void Aplicar()
        {
            // Sin yield, asignaciones de memoria, E/S o callbacks durante el compromiso.
            CambioStock? cambio = Primero;
            while (cambio != null)
            {
                cambio.Producto.Stock = cambio.Nuevo;
                Historial.AgregarNodoPreparado(cambio.Movimiento);
                cambio = cambio.Siguiente;
            }
        }
    }
    public sealed class CatalogoProductos
    {
        private readonly ListaEnlazada<Producto> productos = new ListaEnlazada<Producto>();
        private readonly ListaEnlazada<MovimientoInventario> movimientos = new ListaEnlazada<MovimientoInventario>();
        public IEnumerable<Producto> Listar() => productos.Recorrer();
        public IEnumerable<MovimientoInventario> Movimientos() => movimientos.Recorrer();
        public Producto? Buscar(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo)) return null;
            return productos.Buscar(p => string.Equals(p.Codigo, codigo.Trim(), StringComparison.OrdinalIgnoreCase),
                out Producto p) ? p : null;
        }
        internal void Registrar(string codigo, string nombre, string marca, string categoria, decimal precio, int stock, int minimo)
        {
            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nombre) || precio < 0 || stock < 0 || minimo < 0)
                throw new ArgumentException("Código/nombre obligatorios; precio, stock y mínimo no negativos.");
            if (Buscar(codigo) != null) throw new ArgumentException("El código de producto ya existe.");
            productos.AgregarAlFinal(new Producto(codigo.Trim(), nombre.Trim(), marca.Trim(), categoria.Trim(), precio, stock, minimo));
        }
        internal void Editar(string codigo, string nombre, decimal precio, bool activo)
        {
            Producto p = Buscar(codigo) ?? throw new ArgumentException("Producto inexistente.");
            if (string.IsNullOrWhiteSpace(nombre) || precio < 0) throw new ArgumentException("Nombre o precio inválido.");
            p.Nombre = nombre.Trim(); p.Precio = precio; p.Activo = activo;
        }
        private sealed class Agrupada
        {
            internal readonly Producto Producto;
            internal int Cantidad;
            internal Agrupada(Producto producto, int cantidad) { Producto = producto; Cantidad = cantidad; }
        }
        internal Venta PrepararVenta(IEnumerable<LineaSolicitada> lineas, string autor)
        {
            if (lineas == null) throw new ArgumentException("Carrito vacío.");
            var agrupadas = new ListaEnlazada<Agrupada>();
            foreach (var linea in lineas)
            {
                if (linea == null || linea.Cantidad <= 0) throw new ArgumentException("Cantidades positivas obligatorias.");
                Producto p = Buscar(linea.Codigo) ?? throw new ArgumentException("Producto inexistente.");
                if (!p.Activo) throw new ArgumentException("El producto está desactivado.");
                if (agrupadas.Buscar(a => a.Producto == p, out Agrupada anterior))
                    anterior.Cantidad = checked(anterior.Cantidad + linea.Cantidad);
                else agrupadas.AgregarAlFinal(new Agrupada(p, linea.Cantidad));
            }
            if (agrupadas.EstaVacia()) throw new ArgumentException("Agrega al menos un producto.");
            var detalles = new ListaEnlazada<DetalleVenta>(); decimal total = 0;
            foreach (var a in agrupadas.Recorrer())
            {
                var detalle = new DetalleVenta(a.Producto.Codigo, a.Producto.Nombre, a.Cantidad, a.Producto.Precio);
                total = checked(total + detalle.Subtotal);
                detalles.AgregarAlFinal(detalle);
            }
            return new Venta(detalles, autor, total);
        }
        internal bool Disponible(Venta venta, out string motivo)
        {
            foreach (var d in venta.Recorrer())
            {
                Producto? p = Buscar(d.Codigo);
                if (p == null || !p.Activo || p.Stock < d.Cantidad)
                { motivo = "Stock insuficiente o producto inactivo: " + d.Codigo + ". Requiere revisión manual."; return false; }
            }
            motivo = ""; return true;
        }
        internal PlanStock Preparar(Venta venta, bool reposicion, string referencia, string actor, DateTime fecha)
        {
            var plan = new PlanStock(movimientos);
            CambioStock? ultimo = null; int cantidad = 0;
            foreach (var d in venta.Recorrer())
            {
                Producto p = Buscar(d.Codigo) ?? throw new InvalidOperationException("Producto histórico inexistente.");
                if (!reposicion && (!p.Activo || p.Stock < d.Cantidad)) throw new InvalidOperationException("Stock cambió antes de confirmar.");
                int nuevo = reposicion ? checked(p.Stock + d.Cantidad) : checked(p.Stock - d.Cantidad);
                var movimiento = new MovimientoInventario(p.Codigo, reposicion ? "Reposición por reversa" : "Salida por venta",
                    d.Cantidad, p.Stock, nuevo, referencia, actor, fecha);
                var cambio = new CambioStock(p, nuevo, movimiento);
                if (ultimo == null) plan.Primero = cambio; else ultimo.Siguiente = cambio;
                ultimo = cambio; cantidad = checked(cantidad + 1);
            }
            _ = checked(movimientos.Cantidad + cantidad);
            return plan;
        }
        internal PlanStock PrepararMovimiento(string codigo, bool entrada, int cantidad, string actor, DateTime fecha)
        {
            Producto p = Buscar(codigo) ?? throw new ArgumentException("Producto inexistente.");
            if (!p.Activo || cantidad <= 0) throw new ArgumentException("Producto activo y cantidad positiva obligatorios.");
            int nuevo = entrada ? checked(p.Stock + cantidad) : checked(p.Stock - cantidad);
            if (nuevo < 0) throw new InvalidOperationException("Stock insuficiente.");
            _ = checked(movimientos.Cantidad + 1);
            return new PlanStock(movimientos)
            { Primero = new CambioStock(p, nuevo, new MovimientoInventario(p.Codigo, entrada ? "Entrada" : "Salida",
                cantidad, p.Stock, nuevo, "", actor, fecha)) };
        }
    }
}
