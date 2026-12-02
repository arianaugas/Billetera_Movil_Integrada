using System;
using System.Collections.Generic;

namespace Desafio_Estructura
{
    // Una caja compartida durante TODA la aplicación, independiente del login y los formularios.
    public sealed class AplicacionBilletera
    {
        public ServicioUsuarios Usuarios { get; } = new ServicioUsuarios();
        internal CatalogoProductos Catalogo { get; } = new CatalogoProductos();
        internal ConexionManual Conexion { get; } = new ConexionManual();
        internal ServicioRedAgencias Red { get; }
        internal PuntoDeCobro Motor { get; }
        public AplicacionBilletera() : this(new RelojSistema()) { }
        public AplicacionBilletera(IReloj reloj)
        {
            Red = new ServicioRedAgencias(reloj);
            Motor = new PuntoDeCobro(reloj, Conexion, Catalogo, Red);
            // Los ejemplos usan el mismo generador: 0001..0003; la siguiente alta continúa en 0004.
            Catalogo.RegistrarAutomatico("Aceite 5W30", "Vistony", "Lubricante", 100m, 10, 2);
            Catalogo.RegistrarAutomatico("Aceite 15W40", "Vistony", "Lubricante", 80m, 20, 3);
            Catalogo.RegistrarAutomatico("Filtro", "", "Accesorio", 25m, 15, 2);
        }
        internal void ExigirCaja(SesionUsuario sesion)
        {
            Usuarios.Exigir(sesion, RolUsuario.Administrador, RolUsuario.Ventas);
            Motor.ActorActual = sesion.Usuario.Login;
        }
        internal void ExigirLecturaProductos(SesionUsuario sesion)
        { Usuarios.Exigir(sesion, RolUsuario.Administrador, RolUsuario.Ventas, RolUsuario.Almacen); }
        internal void RegistrarProducto(SesionUsuario sesion, string codigo, string nombre, string marca,
            string categoria, decimal precio, int stock, int minimo)
        {
            Usuarios.Exigir(sesion, RolUsuario.Administrador, RolUsuario.Almacen);
            Catalogo.Registrar(codigo, nombre, marca, categoria, precio, stock, minimo);
        }
        internal string RegistrarProductoAutomatico(SesionUsuario sesion, string nombre, string marca,
            string categoria, decimal precio, int stock, int minimo)
        {
            // Primero permisos: una sesión sin autorización no consume un código.
            Usuarios.Exigir(sesion, RolUsuario.Administrador, RolUsuario.Almacen);
            return Catalogo.RegistrarAutomatico(nombre, marca, categoria, precio, stock, minimo);
        }
        internal string RegistrarProductoCompletoAutomatico(SesionUsuario sesion, string nombre, string marca,
            string categoria, decimal precio, int stock, int minimo)
        {
            Usuarios.Exigir(sesion, RolUsuario.Administrador, RolUsuario.Almacen);
            return Catalogo.RegistrarCompletoAutomatico(nombre, marca, categoria, precio, stock, minimo);
        }
        internal void EditarProducto(SesionUsuario sesion, string codigo, string nombre, decimal precio, bool activo)
        {
            Usuarios.Exigir(sesion, RolUsuario.Administrador);
            Catalogo.Editar(codigo, nombre, precio, activo);
        }
        internal void EditarProducto(SesionUsuario sesion, string codigo, string nombre, string marca,
            string categoria, decimal precio, int minimo)
        {
            Usuarios.Exigir(sesion, RolUsuario.Administrador);
            Catalogo.Editar(codigo, nombre, marca, categoria, precio, minimo);
        }
        internal void Movimiento(SesionUsuario sesion, string codigo, bool entrada, int cantidad)
        {
            Usuarios.Exigir(sesion, RolUsuario.Administrador, RolUsuario.Almacen);
            var plan = Catalogo.PrepararMovimiento(codigo, entrada, cantidad, sesion.Usuario.Login, DateTime.Now);
            plan.Aplicar();
        }
    }

    public sealed class CarritoVenta
    {
        private sealed class Linea
        {
            internal readonly string Codigo;
            internal int Cantidad;
            internal Linea(string codigo, int cantidad) { Codigo = codigo; Cantidad = cantidad; }
        }
        private ListaEnlazada<Linea> lineas = new ListaEnlazada<Linea>();
        private readonly CatalogoProductos catalogo;
        internal CarritoVenta(CatalogoProductos catalogo) { this.catalogo = catalogo; }
        internal void Agregar(string codigo, int cantidad)
        {
            Producto p = catalogo.Buscar(codigo) ?? throw new ArgumentException("Producto inexistente.");
            if (!p.Activo || cantidad <= 0) throw new ArgumentException("Producto activo y cantidad positiva obligatorios.");
            if (lineas.Buscar(l => l.Codigo == p.Codigo, out Linea anterior)) anterior.Cantidad = checked(anterior.Cantidad + cantidad);
            else lineas.AgregarAlFinal(new Linea(p.Codigo, cantidad));
        }
        internal void Quitar(string codigo) => lineas.Eliminar(l => l.Codigo == codigo);
        internal void Vaciar() { lineas = new ListaEnlazada<Linea>(); }
        internal IEnumerable<LineaSolicitada> Lineas()
        { foreach (Linea l in lineas.Recorrer()) yield return new LineaSolicitada(l.Codigo, l.Cantidad); }
    }
}
