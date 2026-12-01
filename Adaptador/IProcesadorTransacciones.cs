using System.Collections.Generic;

namespace BilleteraMovil
{
    /// <summary>
    /// CONTRATO ENTRE LA INTERFAZ Y LA LÓGICA (versión 2).
    /// La interfaz (FormPrincipal) solo conoce esta interfaz y las clases de datos de abajo.
    /// El equipo de lógica debe crear una clase (por ejemplo ProcesadorTransacciones)
    /// que implemente IProcesadorTransacciones usando Cola, Pila, ListaSimple,
    /// ListaDoble y ListaCircular. La interfaz NO toca nodos ni estructuras directamente.
    /// </summary>
    public class ResultadoOperacion
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public string Codigo { get; set; } = "";

        public ResultadoOperacion()
        {
            Mensaje = string.Empty;
        }

        public ResultadoOperacion(bool exito, string mensaje, string codigo = "")
        {
            Exito = exito;
            Mensaje = mensaje;
            Codigo = codigo;
        }
    }

    /// <summary>Una fila lista para mostrar en las tablas de la interfaz.</summary>
    public class OperacionVista
    {
        public string Codigo { get; set; }         // ejemplo: AO-000001
        public string Tipo { get; set; }           // "Pago", "Consulta" o "Reversa"
        public string Cliente { get; set; }        // celular o DNI del pagador
        public string Medio { get; set; }          // "Efectivo", "Yape", "Plin", "SIP" o "Tarjeta"
        public decimal Monto { get; set; }
        public string PagoReferido { get; set; }   // solo consulta y reversa; vacío en pagos
        public string Estado { get; set; }         // "Pendiente", "Confirmado", "Rechazado", "Revertido"...
        public string Hora { get; set; }           // "HH:mm:ss"
        public int Intentos { get; set; }          // reintentos usados (lista circular)
        public int IntentosCiclo { get; set; }
        public string Autor { get; set; } = "";
        public string AtendidoPor { get; set; } = "";
        public string Observacion { get; set; } = "";
    }

    /// <summary>Respuesta de lectura; la operación es una copia para presentación, no un nodo.</summary>
    public class ResultadoConsulta
    {
        public bool Exito { get; }
        public string Mensaje { get; }
        public OperacionVista? Operacion { get; }

        public ResultadoConsulta(bool exito, string mensaje, OperacionVista? operacion)
        {
            Exito = exito;
            Mensaje = mensaje;
            Operacion = operacion;
        }
    }

    public class IndicadoresSistema
    {
        public int TotalPagos { get; set; }        // pagos registrados
        public int EnCola { get; set; }            // por atender
        public int Confirmados { get; set; }
        public int Reversas { get; set; }          // revertidos
        public int Pendientes { get; set; }        // en la lista circular
        public int EnRevision { get; set; }
        public double EsperaPromedioSeg { get; set; }
    }

    public interface IProcesadorTransacciones
    {
        // P1 + P2: valida (V1 a V8) y encola.
        // tipo: "pago" | "consulta" | "reversa".
        // "consulta" conserva el flujo auditado anterior; el botón usa ConsultarOperacion.
        // medioPago: "efectivo" | "app" | "tarjeta"
        // detalleMedio: "Yape" | "Plin" | "SIP" cuando medioPago es "app"; vacío en los demás
        //               (la lógica puede guardarlo para mostrarlo en la columna Medio).
        // codigoReferencia: solo en consulta y reversa.
        // OJO (acordar con el grupo de lógica): en consulta y reversa la interfaz envía
        // monto = 0, medioPago = "" y pagador = "", porque solo importa el código.
        ResultadoOperacion RegistrarOperacion(string tipo, string medioPago, string detalleMedio,
                                              decimal monto, string pagador, string codigoReferencia);

        // Lectura inmediata del pago por código: no registra, no encola ni cambia indicadores.
        ResultadoConsulta ConsultarOperacion(string codigo);

        // Cancela por código de solicitud si está EnCola o EnRevision; no Pendiente.
        ResultadoOperacion CancelarSolicitud(string codigo);

        // P2 a P5: desencola la operación del frente y la atiende.
        // hayConexion alimenta V9 (pago digital sin señal pasa a la lista circular).
        ResultadoOperacion AtenderSiguiente(bool hayConexion);

        // P3: una vuelta de la lista circular de reintentos (máximo 3 intentos por operación).
        ResultadoOperacion ReintentarPendientes(bool hayConexion);

        IList<OperacionVista> ObtenerCola();              // el primero es la primera solicitud activa
        IList<OperacionVista> ObtenerPila();              // el primero es el tope (último abono)
        IList<OperacionVista> ObtenerHistorialAdelante(); // recorrido cabeza a cola (cronológico)
        IList<OperacionVista> ObtenerHistorialAtras();    // recorrido cola a cabeza (más reciente primero)
        IList<OperacionVista> ObtenerReintentos();        // pendientes de la lista circular

        IndicadoresSistema ObtenerIndicadores();
    }
}
