using System.Collections.Generic;

namespace BilleteraMovil
{
    // DTO de pantalla; el almacenamiento autoritativo sigue en listas manuales de Logica.
    public sealed class ProductoVista
    {
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Marca { get; set; } = "";
        public string Categoria { get; set; } = "";
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int Minimo { get; set; }
        public bool Activo { get; set; }
        public override string ToString() => Codigo + " · " + Nombre;
    }
    public sealed class DetalleVista
    {
        public string Codigo { get; set; } = "";
        public string Producto { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Subtotal { get; set; }
    }
    public sealed class UsuarioVista
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Usuario { get; set; } = "";
        public string Rol { get; set; } = "";
        public bool Activo { get; set; }
    }
    public sealed class MovimientoVista
    {
        public string Producto { get; set; } = "";
        public string Tipo { get; set; } = "";
        public int Cantidad { get; set; }
        public int Anterior { get; set; }
        public int Nuevo { get; set; }
        public string Referencia { get; set; } = "";
        public string Actor { get; set; } = "";
        public string Fecha { get; set; } = "";
    }
    // Proyección de lectura para tarjetas; ninguna referencia al dominio o a nodos.
    public sealed class DashboardVista
    {
        public int VentasRecibidas { get; set; }
        public int Confirmadas { get; set; }
        public int Revertidas { get; set; }
        public int EnCola { get; set; }
        public int PendientesConexion { get; set; }
        public int EnRevision { get; set; }
        public decimal ImporteNeto { get; set; }
        public IList<ProductoVista> StockBajo { get; } = new List<ProductoVista>();
        public int ProductosStockBajo => StockBajo.Count;
    }
    public interface IComercio
    {
        bool ModoComercial { get; }
        IList<ProductoVista> Productos();
        IList<DetalleVista> Carrito();
        void AgregarProducto(string codigo, int cantidad);
        void QuitarProducto(string codigo);
        void VaciarCarrito();
        ResultadoOperacion RegistrarVenta(string pagador, string medio);
        IList<DetalleVista> Detalles(string codigo);
        IList<OperacionVista> Revision();
        ResultadoOperacion Reaprobar(string codigo);
        DashboardVista ObtenerResumenDashboard();
    }
}
