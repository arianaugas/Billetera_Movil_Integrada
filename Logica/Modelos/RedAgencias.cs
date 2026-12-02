using System;

namespace Desafio_Estructura
{
    internal sealed class AgenciaRed
    {
        internal string Codigo { get; }
        internal string Nombre { get; }
        internal AgenciaRed(string codigo, string nombre) { Codigo = codigo; Nombre = nombre; }
    }
    internal sealed class ConexionRed
    {
        internal string Origen { get; }
        internal string Destino { get; }
        internal int TiempoMs { get; }
        internal bool Disponible { get; }
        internal ConexionRed(string origen, string destino, int tiempoMs, bool disponible)
        { Origen = origen; Destino = destino; TiempoMs = tiempoMs; Disponible = disponible; }
    }
    internal sealed class RutaRed
    {
        internal bool Disponible { get; }
        internal string Camino { get; }
        internal long? TiempoMs { get; }
        internal RutaRed(bool disponible, string camino, long? tiempoMs)
        { Disponible = disponible; Camino = camino; TiempoMs = tiempoMs; }
    }
    internal enum EstadoEnvio { EnEspera, PendienteRuta, PendienteAcuse, Recibido }

    // Contenido congelado: no guarda referencias a Transaccion, Venta o Producto mutables.
    internal sealed class AvisoSincronizacion
    {
        internal string Id { get; }
        internal string Operacion { get; }
        internal string PagoReferido { get; }
        internal string Origen { get; }
        internal string Destino { get; }
        internal string Autor { get; }
        internal TipoOperacion Tipo { get; }
        internal decimal Monto { get; }
        internal DateTime Fecha { get; }
        internal AvisoSincronizacion(string id, string operacion, string pagoReferido, TipoOperacion tipo,
            decimal monto, string autor, DateTime fecha, string origen, string destino)
        {
            Id = id; Operacion = operacion; PagoReferido = pagoReferido; Tipo = tipo;
            Monto = monto; Autor = autor; Fecha = fecha; Origen = origen; Destino = destino;
        }
    }
    // Metadatos de envío separados del contenido inmutable.
    internal sealed class RegistroEnvio
    {
        internal AvisoSincronizacion Aviso { get; }
        internal EstadoEnvio Estado = EstadoEnvio.EnEspera;
        internal int Intentos;
        internal string Ruta = "";
        internal long? TiempoMs;
        internal DateTime? UltimoIntento, FechaAcuse;
        internal RegistroEnvio(AvisoSincronizacion aviso) { Aviso = aviso; }
    }
    internal sealed class RecepcionCentral
    {
        internal AvisoSincronizacion Aviso { get; }
        internal DateTime Fecha { get; }
        internal string Ruta { get; }
        internal long TiempoMs { get; }
        internal RecepcionCentral(AvisoSincronizacion aviso, DateTime fecha, string ruta, long tiempoMs)
        { Aviso = aviso; Fecha = fecha; Ruta = ruta; TiempoMs = tiempoMs; }
    }
}
