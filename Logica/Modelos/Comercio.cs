using System;
using System.Collections.Generic;

namespace Desafio_Estructura
{
    public enum RolUsuario { Administrador, Ventas, Almacen }

    public sealed class Usuario
    {
        public int Id { get; }
        public string Nombre { get; internal set; }
        public string Login { get; }
        public RolUsuario Rol { get; }
        public bool Activo { get; internal set; } = true;
        internal string Hash { get; }
        internal string Salt { get; }
        internal Usuario(int id, string nombre, string login, RolUsuario rol, string hash, string salt)
        { Id = id; Nombre = nombre; Login = login; Rol = rol; Hash = hash; Salt = salt; }
    }

    // Emitida únicamente por la autenticación. Un usuario de pantalla no crea una sesión.
    public sealed class SesionUsuario
    {
        public Usuario Usuario { get; }
        public bool Vigente { get; internal set; } = true;
        internal SesionUsuario(Usuario usuario) { Usuario = usuario; }
    }

    public sealed class Producto
    {
        public string Codigo { get; }
        public string Nombre { get; internal set; }
        public string Marca { get; internal set; }
        public string Categoria { get; internal set; }
        public decimal Precio { get; internal set; }
        public int Stock { get; internal set; }
        public int Minimo { get; internal set; }
        public bool Activo { get; internal set; } = true;
        internal Producto(string codigo, string nombre, string marca, string categoria,
            decimal precio, int stock, int minimo)
        { Codigo = codigo; Nombre = nombre; Marca = marca; Categoria = categoria;
          Precio = precio; Stock = stock; Minimo = minimo; }
    }

    public sealed class LineaSolicitada
    {
        public string Codigo { get; }
        public int Cantidad { get; }
        public LineaSolicitada(string codigo, int cantidad) { Codigo = codigo; Cantidad = cantidad; }
    }

    // Datos históricos congelados; no comparte nodos con el carrito o el catálogo.
    public sealed class DetalleVenta
    {
        public string Codigo { get; }
        public string Nombre { get; }
        public int Cantidad { get; }
        public decimal Precio { get; }
        public decimal Subtotal { get; }
        public DetalleVenta(string codigo, string nombre, int cantidad, decimal precio)
        { Codigo = codigo; Nombre = nombre; Cantidad = cantidad; Precio = precio;
          Subtotal = decimal.Round(checked(cantidad * precio), 2, MidpointRounding.AwayFromZero); }
    }

    public sealed class Venta
    {
        private readonly ListaEnlazada<DetalleVenta> detalles;
        public string Autor { get; }
        public decimal Total { get; }
        public bool StockAplicado { get; internal set; }
        public bool StockRepuesto { get; internal set; }
        internal Venta(ListaEnlazada<DetalleVenta> detalles, string autor, decimal total)
        { this.detalles = detalles; Autor = autor; Total = total; }
        public IEnumerable<DetalleVenta> Recorrer() => detalles.Recorrer();
    }

    public sealed class MovimientoInventario
    {
        public string CodigoProducto { get; }
        public string Tipo { get; }
        public int Cantidad { get; }
        public int Anterior { get; }
        public int Nuevo { get; }
        public string Referencia { get; }
        public string Actor { get; }
        public DateTime Fecha { get; }
        internal MovimientoInventario(string codigo, string tipo, int cantidad, int anterior,
            int nuevo, string referencia, string actor, DateTime fecha)
        { CodigoProducto = codigo; Tipo = tipo; Cantidad = cantidad; Anterior = anterior;
          Nuevo = nuevo; Referencia = referencia; Actor = actor; Fecha = fecha; }
    }
}
