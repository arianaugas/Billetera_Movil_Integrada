using System;
using System.Collections.Generic;
using Desafio_Estructura;

namespace BilleteraMovil
{
    /// <summary>Traduce el contrato de WinForms al punto de cobro original, sin replicar reglas de negocio.</summary>
    public partial class ProcesadorTransacciones : IProcesadorTransacciones, IComercio
    {
        private readonly ConexionManual _conexion = new ConexionManual();
        private readonly PuntoDeCobro _punto;
        private readonly AplicacionBilletera? _app;
        private readonly SesionUsuario? _sesion;
        private readonly CarritoVenta? _carrito;

        public ProcesadorTransacciones()
        {
            _punto = new PuntoDeCobro(new RelojSistema(), _conexion);
        }
        public ProcesadorTransacciones(AplicacionBilletera app, SesionUsuario sesion)
        {
            _app = app; _sesion = sesion;
            _punto = app.Motor; _conexion = app.Conexion;
            _carrito = new CarritoVenta(app.Catalogo);
        }
        private void ExigirCaja() { if (_app != null) _app.ExigirCaja(_sesion!); }

        public ResultadoOperacion RegistrarOperacion(string tipo, string medioPago, string detalleMedio,
                                                      decimal monto, string pagador, string codigoReferencia)
        {
            ExigirCaja();
            TipoOperacion tipoOperacion;
            if (!Enum.TryParse(tipo, true, out tipoOperacion) || !Enum.IsDefined(typeof(TipoOperacion), tipoOperacion))
                return Convertir(_punto.Recibir(new SolicitudOperacion { Tipo = (TipoOperacion)(-1) }));

            var solicitud = new SolicitudOperacion
            {
                Tipo = tipoOperacion,
                Monto = monto,
                Pagador = pagador,
                CodigoReferencia = codigoReferencia
            };

            if (tipoOperacion == TipoOperacion.Pago)
            {
                MedioPago medio;
                string nombreMedio = string.Equals(medioPago, "app", StringComparison.OrdinalIgnoreCase)
                    ? detalleMedio : medioPago;
                solicitud.Medio = Enum.TryParse(nombreMedio, true, out medio) && Enum.IsDefined(typeof(MedioPago), medio)
                    ? medio : (MedioPago)(-1);
            }

            return Convertir(_punto.Recibir(solicitud));
        }

        public ResultadoConsulta ConsultarOperacion(string codigo)
        {
            ExigirCaja();
            Resultado resultado = _punto.ConsultarPorCodigo(codigo);
            // Cada consulta produce una instantánea nueva, sin entregar el objeto de dominio.
            OperacionVista? vista = resultado.Exito ? ConvertirOperacion(resultado.Transaccion) : null;
            return new ResultadoConsulta(resultado.Exito, resultado.Mensaje, vista);
        }

        public ResultadoOperacion AtenderSiguiente(bool hayConexion)
        {
            ExigirCaja();
            _conexion.Disponible = hayConexion;
            return Convertir(_punto.AtenderSiguiente());
        }

        public ResultadoOperacion CancelarSolicitud(string codigo)
        {
            ExigirCaja();
            return Convertir(_punto.CancelarSolicitud(codigo));
        }

        public ResultadoOperacion ReintentarPendientes(bool hayConexion)
        {
            ExigirCaja();
            _conexion.Disponible = hayConexion;
            List<Resultado> resultados = _punto.ProcesarReintentos();
            if (resultados.Count == 0)
                return new ResultadoOperacion(false, "No hay pagos pendientes.");

            var mensajes = new List<string>();
            bool exito = true;
            foreach (Resultado resultado in resultados)
            {
                mensajes.Add(resultado.Mensaje);
                exito &= resultado.Exito;
            }
            return new ResultadoOperacion(exito, string.Join(Environment.NewLine, mensajes));
        }

        public IList<OperacionVista> ObtenerCola() { ExigirCaja(); return Convertir(_punto.VerCola()); }
        public IList<OperacionVista> ObtenerPila() { ExigirCaja(); return Convertir(_punto.VerPila()); }
        public IList<OperacionVista> ObtenerHistorialAdelante() { ExigirCaja(); return Convertir(_punto.VerHistorialAdelante()); }
        public IList<OperacionVista> ObtenerHistorialAtras() { ExigirCaja(); return Convertir(_punto.VerHistorialAtras()); }
        public IList<OperacionVista> ObtenerReintentos() { ExigirCaja(); return Convertir(_punto.VerPendientes()); }

        public IndicadoresSistema ObtenerIndicadores()
        {
            ExigirCaja();
            Indicadores datos = _punto.ObtenerIndicadores();
            return new IndicadoresSistema
            {
                TotalPagos = datos.Pagos,
                EnCola = datos.PorAtender,
                Confirmados = datos.Confirmados,
                Reversas = datos.Revertidos,
                Pendientes = datos.Pendientes,
                EnRevision = datos.EnRevision,
                EsperaPromedioSeg = datos.EsperaPromedioSegundos
            };
        }

        private static ResultadoOperacion Convertir(Resultado resultado)
        {
            return new ResultadoOperacion(resultado.Exito, resultado.Mensaje, resultado.Transaccion?.Codigo ?? "");
        }

        private static IList<OperacionVista> Convertir(IEnumerable<Transaccion> transacciones)
        {
            var vistas = new List<OperacionVista>();
            foreach (Transaccion t in transacciones)
            {
                vistas.Add(ConvertirOperacion(t));
            }
            return vistas;
        }

        private static OperacionVista ConvertirOperacion(Transaccion t)
        {
            return new OperacionVista
            {
                Codigo = t.Codigo,
                Tipo = t.Tipo.ToString(),
                Cliente = t.Pagador,
                Medio = t.Tipo == TipoOperacion.Pago || t.FechaHoraInicioAtencion.HasValue ? t.Medio.ToString() : "",
                Monto = t.Monto,
                PagoReferido = t.CodigoReferencia,
                Estado = t.Estado.ToString(),
                Hora = t.FechaHoraLlegada.ToString("HH:mm:ss"),
                Intentos = t.Reintentos,
                IntentosCiclo = t.ReintentosCiclo,
                Autor = t.Autor,
                AtendidoPor = t.AtendidoPor,
                Observacion = t.MotivoRevision
            };
        }
    }
}
