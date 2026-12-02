using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio_Estructura
{
    public partial class PuntoDeCobro : IPuntoDeCobro
    {
        public const int MaxReintentos = 3;

        private readonly IReloj reloj;
        private readonly IConexion conexion;
        private readonly GeneradorCodigos generador = new GeneradorCodigos();
        private readonly RegistroOperaciones registro = new RegistroOperaciones();
        private readonly Validador validador;
        private readonly CatalogoProductos? catalogo;
        private readonly ServicioRedAgencias? red;
        internal string ActorActual { get; set; } = "Prototipo";

        // Las cinco estructuras del flujo
        private Cola<Transaccion> cola = new Cola<Transaccion>(); // operaciones esperando turno
        private ListaCircular<Transaccion> reintentos = new ListaCircular<Transaccion>(); // pagos sin señal
        private Pila<Transaccion> abonos = new Pila<Transaccion>(); // pagos completados (para revertir)
        private ListaDoblementeEnlazada<Transaccion> historial = new ListaDoblementeEnlazada<Transaccion>(); // movimientos

        public PuntoDeCobro(IReloj reloj, IConexion conexion) : this(reloj, conexion, null) { }

        internal PuntoDeCobro(IReloj reloj, IConexion conexion, CatalogoProductos? catalogo,
            ServicioRedAgencias? red = null)
        {
            if (reloj == null) throw new ArgumentNullException(nameof(reloj));
            if (conexion == null) throw new ArgumentNullException(nameof(conexion));

            this.reloj = reloj;
            this.conexion = conexion;
            this.catalogo = catalogo;
            this.red = red;
            validador = new Validador(registro);
        }

        internal Resultado RecibirVenta(SolicitudOperacion datos, IEnumerable<LineaSolicitada> lineas)
        {
            if (catalogo == null) return Resultado.Error("Venta", "Catálogo no configurado.");
            Venta venta = catalogo.PrepararVenta(lineas, ActorActual);
            var solicitud = new SolicitudOperacion
            { Tipo = TipoOperacion.Pago, Medio = datos.Medio, Pagador = datos.Pagador,
              Monto = venta.Total, Venta = venta };
            return Recibir(solicitud);
        }

        public IEnumerable<Transaccion> VerRevision()
        {
            foreach (Transaccion t in registro.Recorrer())
                if (t.Estado == EstadoOperacion.EnRevision) yield return t;
        }

        internal IEnumerable<DetalleVenta> Detalles(string codigo)
        {
            if (!registro.BuscarPorCodigo(codigo, out Transaccion t)) return Array.Empty<DetalleVenta>();
            if (t.Tipo == TipoOperacion.Reversa && registro.BuscarPorCodigo(t.CodigoReferencia, out Transaccion original)) t = original;
            return t.Venta?.Recorrer() ?? Array.Empty<DetalleVenta>();
        }

        internal Resultado Reaprobar(string codigo)
        {
            if (!registro.BuscarPorCodigo(codigo, out Transaccion t) || t.Estado != EstadoOperacion.EnRevision || t.Venta == null)
                return Resultado.Error("Revision", "Solo se puede aprobar una venta en revisión.");
            if (!catalogo!.Disponible(t.Venta, out string motivo)) return Resultado.Error("Revision", motivo, t);
            if (cola.EstaLlena()) return Resultado.Error("Revision", "La cola está llena.", t);
            var nodo = new Nodo<Transaccion>(t);
            DateTime fecha = reloj.Ahora();
            Resultado resultado = Resultado.Ok(t.Codigo + " reaprobada al final de la cola; conserva código y detalle.", t);
            t.Estado = EstadoOperacion.EnCola; t.MotivoRevision = "";
            t.FechaHoraReaprobacion = fecha; t.ReintentosCiclo = 0;
            cola.EncolarNodoPreparado(nodo);
            return resultado;
        }

        // ---------------------------------------------------------------
        // P1: RECIBIR. Valida, genera código y hora, registra y encola.
        // ---------------------------------------------------------------
        public Resultado Recibir(SolicitudOperacion solicitud)
        {
            DateTime ahora = reloj.Ahora();

            // V1, V2, V8, V3, V4, V5
            Resultado valida = validador.ValidarSolicitud(solicitud, ahora);
            if (!valida.Exito) return valida;

            // El código y la hora los pone la lógica, no la interfaz
            if (catalogo != null) solicitud.Autor = ActorActual;
            Transaccion t = new Transaccion(generador.Siguiente(), ahora, solicitud);

            if (t.Tipo == TipoOperacion.Pago)
            {
                t.Pagador = solicitud.Pagador.Trim();
            }
            else
            {
                // Reversa y consulta: pagador, medio y monto se copian del pago original al atenderlas
                t.Pagador = null;
                t.Medio = default(MedioPago);
                t.Monto = 0m;
            }

            // V6 y V7
            Resultado identidad = validador.ValidarMarcaYCodigo(t);
            if (!identidad.Exito) return identidad;

            registro.Agregar(t);   // el registro guarda TODAS las operaciones recibidas (estado EnCola)
            cola.Enqueue(t);

            return Resultado.Ok("Operación " + t.Codigo + " recibida y en cola.", t);
        }

        // Cancelación lógica: localiza la solicitud por su código, no por el pago referido.
        // No elimina del registro/ABB ni modifica los enlaces de la cola.
        public Resultado CancelarSolicitud(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return Resultado.Error("V8", "Seleccione una solicitud en cola.");

            Transaccion solicitud;
            if (!registro.BuscarPorCodigo(codigo, out solicitud))
                return Resultado.Error("V10", "No existe una solicitud con el código " + codigo.Trim() + ".");

            if (solicitud.Estado != EstadoOperacion.EnCola && solicitud.Estado != EstadoOperacion.EnRevision)
                return Resultado.Error("Cancelacion", "Solo se pueden cancelar solicitudes en cola o en revisión. " +
                    solicitud.Codigo + " está " + solicitud.Estado + ".", solicitud);

            solicitud.Estado = EstadoOperacion.Cancelada;
            solicitud.CanceladoPor = ActorActual;
            return Resultado.Ok("Solicitud " + solicitud.Codigo +
                " cancelada; no se ejecutará y su registro se conserva.", solicitud);
        }

        // ---------------------------------------------------------------
        // P2: ATENDER. Retira por el frente; omite canceladas y atiende una activa.
        // ---------------------------------------------------------------
        public Resultado AtenderSiguiente()
        {
            Transaccion t;
            while (cola.VerFrente(out t))
            {
                // Se descarta antes de tomar la hora o aplicar cualquier efecto financiero.
                if (t.Estado == EstadoOperacion.Cancelada)
                {
                    cola.Dequeue(out _);
                    continue;
                }

                PlanComercial? plan;
                try
                {
                    plan = PrepararComercial(t);
                }
                catch (Exception ex)
                {
                    return Resultado.Error("Preparacion", "No se aplicó la operación: " + ex.Message, t);
                }
                if (plan != null)
                {
                    cola.Dequeue(out _);
                    AplicarComercial(t, plan);
                    return plan.Respuesta;
                }

                cola.Dequeue(out _);
                t.FechaHoraInicioAtencion = reloj.Ahora();
                t.AtendidoPor = ActorActual;

                switch (t.Tipo)
                {
                    case TipoOperacion.Pago: return AtenderPago(t);
                    case TipoOperacion.Consulta: return AtenderConsulta(t);
                    default: return AtenderReversa(t);
                }
            }
            return Resultado.Error(null, "No hay operaciones por atender.");
        }

        // P3 y P4: pago
        private Resultado AtenderPago(Transaccion t)
        {
            // V9: si el medio necesita conexión y no hay, pasa a la lista circular de reintentos
            if (t.Medio.RequiereConexion() && !conexion.HayConexion(t))
            {
                t.Estado = EstadoOperacion.Pendiente;
                reintentos.AgregarAlFinal(t);
                return Resultado.Ok(t.Codigo + ": sin señal, queda pendiente para reintento.", t);
            }

            return CompletarPago(t);
        }

        // Completa un pago: vuelve a revisar V5, lo marca Completada, lo anota en el historial y lo apila.
        // (La parte 2 lo reutiliza para los reintentos.)
        private Resultado CompletarPago(Transaccion t)
        {
            Resultado limite = validador.ValidarLimiteDiario(t);
            if (!limite.Exito)
                return Rechazar(t, limite.Regla, limite.Mensaje);

            t.Estado = EstadoOperacion.Completada;
            historial.AgregarAlFinal(t);
            abonos.Push(t);

            return Resultado.Ok(t.Codigo + " completado (" + t.Medio + ", S/ " + t.Monto.ToString("F2") + ").", t);
        }

        // ---------------------------------------------------------------
        // P3 (parte 2): REINTENTAR. Recorre UNA vuelta de la lista circular de pendientes.
        // Cada visita cuenta como un reintento. Si hay señal el pago se completa (o se rechaza por V5);
        // si no hay señal y ya van MaxReintentos fallos, se rechaza y se retira; si no, sigue pendiente.
        // La parada es explícita (se fija la cantidad al empezar), así que nunca hay bucle infinito.
        // ---------------------------------------------------------------
        public List<Resultado> ProcesarReintentos()
        {
            int visitas = reintentos.Cantidad;   // una vuelta completa, sin importar cuántos salgan
            List<Resultado> resultados = new List<Resultado>(visitas);

            for (int i = 0; i < visitas; i++)
            {
                Transaccion t;
                if (!reintentos.VerActual(out t)) break;

                if (catalogo != null)
                {
                    int acumulados, ciclo;
                    bool conectado;
                    PlanComercial? plan;
                    Resultado respuesta;
                    try
                    {
                        acumulados = checked(t.Reintentos + 1);
                        ciclo = checked(t.ReintentosCiclo + 1);
                        conectado = conexion.HayConexion(t);
                        plan = conectado ? PrepararPagoComercial(t, reloj.Ahora(), true) : null;
                        respuesta = plan?.Respuesta ?? (ciclo >= MaxReintentos
                            ? Resultado.Error("V9", t.Codigo + " rechazada: sin conexión tras tres reintentos.", t)
                            : Resultado.Ok(t.Codigo + ": sigue sin señal (reintento " + ciclo + " de 3).", t));
                    }
                    catch (Exception ex)
                    {
                        resultados.Add(Resultado.Error("Preparacion", "Se conserva pendiente: " + ex.Message, t));
                        break;
                    }
                    if (conectado || ciclo >= MaxReintentos) reintentos.RetirarActual(out _);
                    else reintentos.Avanzar();
                    t.Reintentos = acumulados; t.ReintentosCiclo = ciclo;
                    if (plan != null) AplicarComercial(t, plan);
                    else if (ciclo >= MaxReintentos) { t.Estado = EstadoOperacion.Rechazada; t.MotivoRechazo = "Sin conexión"; }
                    resultados.Add(respuesta);
                    continue;
                }

                t.Reintentos++;

                if (conexion.HayConexion(t))
                {
                    reintentos.RetirarActual(out t);     // sale de la lista circular; el cursor pasa al siguiente
                    resultados.Add(CompletarPago(t));    // vuelve a validar V5 con el acumulado actual
                }
                else if (t.Reintentos >= MaxReintentos)
                {
                    reintentos.RetirarActual(out t);
                    resultados.Add(Rechazar(t, "V9", "sin conexión tras " + MaxReintentos + " reintentos."));
                }
                else
                {
                    reintentos.Avanzar();
                    resultados.Add(Resultado.Ok(t.Codigo + ": sigue sin señal (reintento " + t.Reintentos + " de " + MaxReintentos + ").", t));
                }
            }
            return resultados;
        }

        // Lectura inmediata mediante el ABB. No crea una operación ni consume un código.
        // Encontrar un pago pendiente, rechazado o revertido también es una consulta exitosa.
        public Resultado ConsultarPorCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return Resultado.Error("V8", "Ingrese el código de la operación.");

            Transaccion pago;
            if (!registro.BuscarPorCodigo(codigo, out pago) || pago.Tipo != TipoOperacion.Pago)
                return Resultado.Error("V10", "No existe un pago con el código " + codigo.Trim() + ".");

            return Resultado.Ok("El pago " + pago.Codigo + " está " + pago.Estado + ".", pago);
        }

        // P5: consulta auditada del contrato anterior; continúa disponible por compatibilidad.
        // La interfaz usa ConsultarPorCodigo para consultar sin pasar por la cola.
        private Resultado AtenderConsulta(Transaccion t)
        {
            Transaccion original;
            if (!registro.BuscarPorCodigo(t.CodigoReferencia, out original) || original.Tipo != TipoOperacion.Pago)
                return Rechazar(t, "V10", "No existe un pago con el código " + t.CodigoReferencia + ".");

            CopiarDatos(t, original);
            t.Estado = EstadoOperacion.Completada;

            return Resultado.Ok("Consulta " + t.Codigo + ": el pago " + original.Codigo + " está " + original.Estado + ".", t);
        }

        // P5: reversa (solo se puede revertir el abono que está en el tope de la pila)
        private Resultado AtenderReversa(Transaccion t)
        {
            Transaccion original;
            if (!registro.BuscarPorCodigo(t.CodigoReferencia, out original) || original.Tipo != TipoOperacion.Pago)
                return Rechazar(t, "V10", "No existe un pago con el código " + t.CodigoReferencia + ".");

            if (original.Estado != EstadoOperacion.Completada)
                return Rechazar(t, "V10", "El pago " + original.Codigo + " no está completado (estado: " + original.Estado + ").");

            Transaccion tope;
            if (!abonos.Top(out tope))
                return Rechazar(t, "V10", "No hay abonos completados por revertir.");

            if (!string.Equals(tope.Codigo, original.Codigo, StringComparison.OrdinalIgnoreCase))
                return Rechazar(t, "V10", "Solo se puede revertir el último abono completado (" + tope.Codigo + ").");

            abonos.Pop(out tope);                       // sale el tope de la pila
            original.Estado = EstadoOperacion.Revertida;

            CopiarDatos(t, original);
            t.Monto = -original.Monto;                  // la reversa queda con monto negativo, como en el registro de observación
            t.Estado = EstadoOperacion.Completada;
            historial.AgregarAlFinal(t);

            return Resultado.Ok("Reversa " + t.Codigo + ": el pago " + original.Codigo + " queda Revertido (S/ " + original.Monto.ToString("F2") + ").", t);
        }

        // ---------- auxiliares ----------

        private Resultado Rechazar(Transaccion t, string regla, string motivo)
        {
            t.Estado = EstadoOperacion.Rechazada;
            t.MotivoRechazo = motivo;
            return Resultado.Error(regla, t.Codigo + " rechazada: " + motivo, t);
        }

        private static void CopiarDatos(Transaccion destino, Transaccion origen)
        {
            destino.Pagador = origen.Pagador;
            destino.Medio = origen.Medio;
            destino.Monto = origen.Monto;
        }

        // INDICADORES: todo se calcula recorriendo el registro (una sola pasada)
        public Indicadores ObtenerIndicadores()
        {
            Indicadores ind = new Indicadores();
            double sumaEspera = 0;
            int atendidas = 0;

            foreach (Transaccion t in registro.Recorrer())
            {
                ind.TotalOperaciones++;

                if (t.Tipo == TipoOperacion.Pago)
                {
                    ind.Pagos++;
                    if (t.Estado == EstadoOperacion.Completada) ind.Confirmados++;
                    if (t.Estado == EstadoOperacion.Revertida) ind.Revertidos++;
                }
                else if (t.Tipo == TipoOperacion.Consulta)
                {
                    ind.Consultas++;
                }
                else if (t.Estado == EstadoOperacion.Completada)
                {
                    ind.Reversas++;   // solo cuenta las reversas que se aplicaron
                }

                if (t.Estado == EstadoOperacion.EnCola) ind.PorAtender++;
                if (t.Estado == EstadoOperacion.Pendiente) ind.Pendientes++;
                if (t.Estado == EstadoOperacion.EnRevision) ind.EnRevision++;
                if (t.Estado == EstadoOperacion.Rechazada) ind.Rechazadas++;

                if (t.Reintentos > 0)
                {
                    ind.OperacionesConReintentos++;
                    ind.ReintentosTotales += t.Reintentos;
                }

                if (t.Espera.HasValue)
                {
                    double segundos = t.Espera.Value.TotalSeconds;
                    sumaEspera += segundos;
                    atendidas++;
                    if (segundos > ind.EsperaMaximaSegundos) ind.EsperaMaximaSegundos = segundos;
                    if (segundos > 60) ind.EsperasMayoresAUnMinuto++;
                }
            }

            if (atendidas > 0) ind.EsperaPromedioSegundos = sumaEspera / atendidas;
            return ind;
        }




        // ---------------------------------------------------------------
        // Lectura para la interfaz (recorren sin modificar nada)
        // ---------------------------------------------------------------
        // Vista de solicitudes activas; los nodos cancelados se retiran por turno al atender.
        public IEnumerable<Transaccion> VerCola()
        {
            foreach (Transaccion t in cola.Recorrer())
                if (t.Estado == EstadoOperacion.EnCola)
                    yield return t;
        }
        public IEnumerable<Transaccion> VerPendientes() { return reintentos.Recorrer(); }
        public IEnumerable<Transaccion> VerHistorialAdelante() { return historial.Recorrer(); }
        public IEnumerable<Transaccion> VerHistorialAtras() { return historial.RecorrerInverso(); }
        public IEnumerable<Transaccion> VerPila() { return abonos.Recorrer(); }   // del tope a la base
    }
}
