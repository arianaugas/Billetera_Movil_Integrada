using System;
using System.Collections.Generic;
using Desafio_Estructura;

namespace BilleteraMovil
{
    public partial class ProcesadorTransacciones : IRedAgencias
    {
        private ServicioRedAgencias ExigirRed()
        {
            if (_app == null) throw new InvalidOperationException("La red requiere una sesión comercial.");
            _app.Usuarios.Exigir(_sesion!, RolUsuario.Administrador);
            return _app.Red;
        }
        public IList<AgenciaVista> AgenciasRed()
        {
            var red = ExigirRed();
            var lista = new List<AgenciaVista>();
            foreach (var a in red.Grafo.Agencias())
                lista.Add(new AgenciaVista { Codigo = a.Codigo, Nombre = a.Nombre });
            return lista;
        }
        public IList<ConexionVista> ConexionesRed()
        {
            var red = ExigirRed();
            var lista = new List<ConexionVista>();
            foreach (var c in red.Grafo.Conexiones())
                lista.Add(new ConexionVista { Origen = c.Origen, Destino = c.Destino,
                    TiempoMs = c.TiempoMs, Disponible = c.Disponible });
            return lista;
        }
        public void ConfigurarConexionRed(string origen, string destino, int tiempoMs, bool disponible) =>
            ExigirRed().Grafo.ConfigurarConexion(origen, destino, tiempoMs, disponible);
        public RutaVista CalcularRutaRed(string origen, string destino)
        {
            RutaRed ruta = ExigirRed().Grafo.CalcularRuta(origen, destino);
            return new RutaVista { Disponible = ruta.Disponible, Camino = ruta.Camino, TiempoMs = ruta.TiempoMs,
                Mensaje = ruta.Disponible ? ruta.Camino + Environment.NewLine +
                    "Tiempo total estimado: " + ruta.TiempoMs + " ms."
                    : "Sin ruta disponible entre " + origen + " y " + destino + "." };
        }
        private static string FechaRed(DateTime? fecha) => fecha?.ToString("dd/MM/yyyy HH:mm:ss") ?? "";
        private static string TipoAviso(TipoOperacion tipo) => tipo == TipoOperacion.Pago ? "Pago confirmado" : "Reversa confirmada";
        public IList<EnvioVista> AvisosRed()
        {
            var red = ExigirRed();
            var lista = new List<EnvioVista>();
            foreach (RegistroEnvio e in red.Envios())
            {
                AvisoSincronizacion a = e.Aviso;
                lista.Add(new EnvioVista { Id = a.Id, Operacion = a.Operacion, PagoReferido = a.PagoReferido,
                    Tipo = TipoAviso(a.Tipo), Monto = a.Monto, Autor = a.Autor, Origen = a.Origen, Destino = a.Destino,
                    Estado = e.Estado switch { EstadoEnvio.EnEspera => "En espera de envío",
                        EstadoEnvio.PendienteRuta => "Pendiente: sin ruta",
                        EstadoEnvio.PendienteAcuse => "Pendiente: sin acuse", _ => "Recibido con acuse" },
                    Intentos = e.Intentos, Ruta = e.Ruta, TiempoMs = e.TiempoMs, Creado = FechaRed(a.Fecha),
                    UltimoIntento = FechaRed(e.UltimoIntento), Acuse = FechaRed(e.FechaAcuse) });
            }
            return lista;
        }
        public IList<RecepcionVista> RecepcionesRed()
        {
            var red = ExigirRed();
            var lista = new List<RecepcionVista>();
            foreach (RecepcionCentral r in red.Recepciones())
                lista.Add(new RecepcionVista { Id = r.Aviso.Id, Operacion = r.Aviso.Operacion,
                    Tipo = TipoAviso(r.Aviso.Tipo), PagoReferido = r.Aviso.PagoReferido, Monto = r.Aviso.Monto,
                    Origen = r.Aviso.Origen, Destino = r.Aviso.Destino, Recibido = FechaRed(r.Fecha),
                    Ruta = r.Ruta, TiempoMs = r.TiempoMs });
            return lista;
        }
        public string ProcesarEnviosRed(bool perderPrimerAcuse = false) => ExigirRed().ProcesarEnvios(perderPrimerAcuse);
    }
}
