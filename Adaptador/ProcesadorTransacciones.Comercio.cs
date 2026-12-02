using System;
using System.Collections.Generic;
using Desafio_Estructura;

namespace BilleteraMovil
{
    public partial class ProcesadorTransacciones
    {
        public bool ModoComercial => _app != null;
        public IList<ProductoVista> Productos()
        {
            if (_app == null) return new List<ProductoVista>();
            _app.ExigirLecturaProductos(_sesion!);
            var vistas = new List<ProductoVista>();
            foreach (Producto p in _app.Catalogo.Listar())
                vistas.Add(new ProductoVista { Codigo = p.Codigo, Nombre = p.Nombre, Marca = p.Marca, Categoria = p.Categoria,
                    Precio = p.Precio, Stock = p.Stock, Minimo = p.Minimo, Activo = p.Activo });
            return vistas;
        }
        public void AgregarProducto(string codigo, int cantidad) { ExigirCaja(); _carrito!.Agregar(codigo, cantidad); }
        public void QuitarProducto(string codigo) { ExigirCaja(); _carrito!.Quitar(codigo); }
        public void VaciarCarrito() { ExigirCaja(); _carrito!.Vaciar(); }
        public IList<DetalleVista> Carrito()
        {
            ExigirCaja(); var lista = new List<DetalleVista>();
            if (_carrito == null) return lista;
            foreach (LineaSolicitada linea in _carrito.Lineas())
            {
                Producto p = _app!.Catalogo.Buscar(linea.Codigo)!;
                var d = new DetalleVenta(p.Codigo, p.Nombre, linea.Cantidad, p.Precio);
                lista.Add(Vista(d));
            }
            return lista;
        }
        public ResultadoOperacion RegistrarVenta(string pagador, string medio)
        {
            ExigirCaja();
            if (!Enum.TryParse(medio, true, out MedioPago pago)) return new ResultadoOperacion(false, "Medio inválido.");
            Resultado resultado = _punto.RecibirVenta(new SolicitudOperacion { Pagador = pagador, Medio = pago }, _carrito!.Lineas());
            if (resultado.Exito) _carrito.Vaciar();
            return Convertir(resultado);
        }
        public IList<DetalleVista> Detalles(string codigo)
        {
            ExigirCaja(); var lista = new List<DetalleVista>();
            foreach (DetalleVenta d in _punto.Detalles(codigo)) lista.Add(Vista(d));
            return lista;
        }
        private static DetalleVista Vista(DetalleVenta d) => new DetalleVista
        { Codigo = d.Codigo, Producto = d.Nombre, Cantidad = d.Cantidad, Precio = d.Precio, Subtotal = d.Subtotal };
        public IList<OperacionVista> Revision() { ExigirCaja(); return Convertir(_punto.VerRevision()); }
        public ResultadoOperacion Reaprobar(string codigo) { ExigirCaja(); return Convertir(_punto.Reaprobar(codigo)); }

        public void RegistrarProducto(string codigo, string nombre, string marca, string categoria, decimal precio, int stock, int minimo)
        { _app!.RegistrarProducto(_sesion!, codigo, nombre, marca, categoria, precio, stock, minimo); }
        public string RegistrarProductoAutomatico(string nombre, string marca, string categoria, decimal precio, int stock, int minimo)
        { return _app!.RegistrarProductoAutomatico(_sesion!, nombre, marca, categoria, precio, stock, minimo); }
        public string RegistrarProductoCompletoAutomatico(string nombre, string marca, string categoria, decimal precio, int stock, int minimo)
        { return _app!.RegistrarProductoCompletoAutomatico(_sesion!, nombre, marca, categoria, precio, stock, minimo); }
        public void EditarProducto(string codigo, string nombre, decimal precio, bool activo)
        { _app!.EditarProducto(_sesion!, codigo, nombre, precio, activo); }
        public void EditarProducto(string codigo, string nombre, string marca, string categoria, decimal precio, int minimo)
        { _app!.EditarProducto(_sesion!, codigo, nombre, marca, categoria, precio, minimo); }
        public void Movimiento(string codigo, bool entrada, int cantidad)
        { _app!.Movimiento(_sesion!, codigo, entrada, cantidad); }
        public IList<MovimientoVista> Movimientos()
        {
            _app!.Usuarios.Exigir(_sesion!, RolUsuario.Administrador, RolUsuario.Almacen);
            var lista = new List<MovimientoVista>();
            foreach (var m in _app.Catalogo.Movimientos()) lista.Add(new MovimientoVista
            { Producto = m.CodigoProducto, Tipo = m.Tipo, Cantidad = m.Cantidad, Anterior = m.Anterior, Nuevo = m.Nuevo,
              Referencia = m.Referencia, Actor = m.Actor, Fecha = m.Fecha.ToString("dd/MM/yyyy HH:mm:ss") });
            return lista;
        }
        public IList<UsuarioVista> Usuarios()
        {
            var lista = new List<UsuarioVista>();
            foreach (Usuario u in _app!.Usuarios.Listar(_sesion!))
                lista.Add(new UsuarioVista { Id = u.Id, Nombre = u.Nombre, Usuario = u.Login, Rol = u.Rol.ToString(), Activo = u.Activo });
            return lista;
        }
        public void CrearUsuario(string nombre, string login, string password, string rol)
        {
            if (!Enum.TryParse(rol, out RolUsuario r)) throw new ArgumentException("Rol inválido.");
            _app!.Usuarios.Crear(_sesion!, nombre, login, password, r);
        }
        public void ActivarUsuario(int id, bool activo) { _app!.Usuarios.CambiarActivo(_sesion!, id, activo); }
        public DashboardVista ObtenerResumenDashboard()
        {
            _app!.Usuarios.Exigir(_sesion!, RolUsuario.Administrador);
            Indicadores ind = _punto.ObtenerIndicadores();
            decimal neto = 0;
            foreach (Transaccion t in _punto.VerHistorialAdelante()) neto = checked(neto + t.Monto);
            var vista = new DashboardVista
            {
                VentasRecibidas = ind.Pagos, Confirmadas = ind.Confirmados, Revertidas = ind.Revertidos,
                EnCola = ind.PorAtender, PendientesConexion = ind.Pendientes, EnRevision = ind.EnRevision,
                ImporteNeto = neto
            };
            foreach (Producto p in _app.Catalogo.Listar())
                if (p.Activo && p.Stock <= p.Minimo)
                    vista.StockBajo.Add(new ProductoVista
                    {
                        Codigo = p.Codigo, Nombre = p.Nombre, Marca = p.Marca, Categoria = p.Categoria,
                        Precio = p.Precio, Stock = p.Stock, Minimo = p.Minimo, Activo = p.Activo
                    });
            return vista;
        }
        public string ResumenDashboard()
        {
            DashboardVista vista = ObtenerResumenDashboard();
            return "Ventas recibidas: " + vista.VentasRecibidas + "    Confirmadas: " + vista.Confirmadas +
                "    Revertidas: " + vista.Revertidas + Environment.NewLine +
                "En cola: " + vista.EnCola + "    Pendientes de conexión: " + vista.PendientesConexion +
                "    En revisión: " + vista.EnRevision + Environment.NewLine +
                "Importe neto: S/ " + vista.ImporteNeto.ToString("F2") + "    Productos con stock bajo: " + vista.ProductosStockBajo;
        }
    }
}
