using System;
using System.Collections.Generic;

namespace Desafio_Estructura
{
    // Simulación secuencial en memoria. CENTRAL solo registra avisos; nunca ejecuta cobros.
    internal sealed class ServicioRedAgencias
    {
        internal const string Local = "LOCAL", Central = "CENTRAL";
        internal GrafoAgencias Grafo { get; } = new GrafoAgencias();
        private readonly IReloj reloj;
        private readonly ListaEnlazada<RegistroEnvio> diario = new ListaEnlazada<RegistroEnvio>();
        private readonly Cola<RegistroEnvio> envios = new Cola<RegistroEnvio>();
        private readonly ListaEnlazada<RecepcionCentral> recibidos = new ListaEnlazada<RecepcionCentral>();
        private long ultimoId;
        internal int Pendientes { get; private set; }
        internal int Recibidos => recibidos.Cantidad;

        internal ServicioRedAgencias(IReloj reloj)
        {
            this.reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
            Grafo.AgregarAgencia(Local, "Caja local (origen de las operaciones)");
            Grafo.AgregarAgencia("AGENCIA-B", "Agencia B (tránsito simulado)");
            Grafo.AgregarAgencia("CORRESPONSAL", "Corresponsal (tránsito simulado)");
            Grafo.AgregarAgencia(Central, "Central (receptora de registros)");
            Grafo.Conectar(Local, "AGENCIA-B", 2);
            Grafo.Conectar("AGENCIA-B", Central, 3);
            Grafo.Conectar(Local, Central, 9);
            Grafo.Conectar(Local, "CORRESPONSAL", 4);
            Grafo.Conectar("CORRESPONSAL", Central, 4);
        }
        internal sealed class PlanAviso
        {
            internal readonly long Id;
            internal readonly int TotalPendientes;
            internal readonly Nodo<RegistroEnvio> Diario, Cola;
            internal PlanAviso(long id, int pendientes, RegistroEnvio registro)
            {
                Id = id; TotalPendientes = pendientes;
                Diario = new Nodo<RegistroEnvio>(registro);
                Cola = new Nodo<RegistroEnvio>(registro); // Dos nodos exclusivos, mismo registro.
            }
        }
        internal PlanAviso PrepararAviso(Transaccion t, DateTime fecha, Transaccion? original = null)
        {
            if (t.Tipo != TipoOperacion.Pago && t.Tipo != TipoOperacion.Reversa)
                throw new ArgumentException("Solo se sincronizan confirmaciones de pagos y reversas.");
            long id = checked(ultimoId + 1);
            int pendientes = checked(Pendientes + 1);
            _ = checked(diario.Cantidad + 1);
            var aviso = new AvisoSincronizacion("SYNC-" + id.ToString("D6"), t.Codigo,
                original?.Codigo ?? "", t.Tipo, original == null ? t.Monto : -original.Monto,
                t.Autor, fecha, Local, Central);
            return new PlanAviso(id, pendientes, new RegistroEnvio(aviso));
        }
        internal void AplicarAviso(PlanAviso plan)
        {
            // Solo asignaciones/enlaces preparados: sin cálculo de rutas, receptor, reloj ni E/S.
            diario.AgregarNodoPreparado(plan.Diario);
            envios.EncolarNodoPreparado(plan.Cola);
            ultimoId = plan.Id; Pendientes = plan.TotalPendientes;
        }
        internal IEnumerable<RegistroEnvio> Envios() => diario.Recorrer();
        internal IEnumerable<RecepcionCentral> Recepciones() => recibidos.Recorrer();

        internal string ProcesarEnvios(bool perderPrimerAcuse = false)
        {
            int limite = Pendientes, entregados = 0;
            if (limite == 0) return "No hay avisos pendientes de envío.";
            for (int i = 0; i < limite && envios.VerFrente(out RegistroEnvio envio); i++)
            {
                // Preparar todos los valores y el nodo receptor antes de retirar o mutar el frente.
                RutaRed ruta = Grafo.CalcularRuta(envio.Aviso.Origen, envio.Aviso.Destino);
                DateTime fecha = reloj.Ahora();
                int intentos = checked(envio.Intentos + 1);
                Nodo<RecepcionCentral>? nodo = null;
                if (ruta.Disponible &&
                    !recibidos.Buscar(r => r.Aviso.Id == envio.Aviso.Id, out _))
                {
                    _ = checked(recibidos.Cantidad + 1);
                    nodo = new Nodo<RecepcionCentral>(new RecepcionCentral(envio.Aviso, fecha,
                        ruta.Camino, ruta.TiempoMs!.Value));
                }
                bool perder = ruta.Disponible && perderPrimerAcuse && i == 0;
                string respuesta = !ruta.Disponible
                    ? "Sin ruta a CENTRAL. " + envio.Aviso.Id + " queda al frente; los posteriores esperan (FIFO)."
                    : perder
                        ? "CENTRAL recibió " + envio.Aviso.Id + ", pero se simuló pérdida del acuse. Reintente sin perder acuse."
                        : "";
                envio.Intentos = intentos; envio.UltimoIntento = fecha;
                envio.Ruta = ruta.Camino; envio.TiempoMs = ruta.TiempoMs;
                if (nodo != null) recibidos.AgregarNodoPreparado(nodo);
                if (!ruta.Disponible || perder)
                {
                    envio.Estado = perder ? EstadoEnvio.PendienteAcuse : EstadoEnvio.PendienteRuta;
                    return respuesta;
                }
                envio.Estado = EstadoEnvio.Recibido; envio.FechaAcuse = fecha;
                envios.Dequeue(out _); Pendientes--; entregados++;
            }
            return entregados + " aviso(s) con acuse de CENTRAL. No se repitieron cobros ni movimientos de stock.";
        }
    }
}
