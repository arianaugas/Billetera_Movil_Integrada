using System.Collections.Generic;

namespace BilleteraMovil
{
    public interface IRedAgencias
    {
        IList<AgenciaVista> AgenciasRed();
        IList<ConexionVista> ConexionesRed();
        void ConfigurarConexionRed(string origen, string destino, int tiempoMs, bool disponible);
        RutaVista CalcularRutaRed(string origen, string destino);
        IList<EnvioVista> AvisosRed();
        IList<RecepcionVista> RecepcionesRed();
        string ProcesarEnviosRed(bool perderPrimerAcuse = false);
    }
    public sealed class AgenciaVista
    {
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public override string ToString() => Codigo;
    }
    public sealed class ConexionVista
    {
        public string Origen { get; set; } = "";
        public string Destino { get; set; } = "";
        public int TiempoMs { get; set; }
        public bool Disponible { get; set; }
    }
    public sealed class RutaVista
    {
        public bool Disponible { get; set; }
        public string Camino { get; set; } = "";
        public long? TiempoMs { get; set; }
        public string Mensaje { get; set; } = "";
    }
    public sealed class EnvioVista
    {
        public string Id { get; set; } = "";
        public string Operacion { get; set; } = "";
        public string Tipo { get; set; } = "";
        public string PagoReferido { get; set; } = "";
        public decimal Monto { get; set; }
        public string Autor { get; set; } = "";
        public string Origen { get; set; } = "";
        public string Destino { get; set; } = "";
        public string Estado { get; set; } = "";
        public int Intentos { get; set; }
        public string Ruta { get; set; } = "";
        public long? TiempoMs { get; set; }
        public string Creado { get; set; } = "";
        public string UltimoIntento { get; set; } = "";
        public string Acuse { get; set; } = "";
    }
    public sealed class RecepcionVista
    {
        public string Id { get; set; } = "";
        public string Operacion { get; set; } = "";
        public string Tipo { get; set; } = "";
        public string PagoReferido { get; set; } = "";
        public decimal Monto { get; set; }
        public string Origen { get; set; } = "";
        public string Destino { get; set; } = "";
        public string Recibido { get; set; } = "";
        public string Ruta { get; set; } = "";
        public long TiempoMs { get; set; }
    }
}
