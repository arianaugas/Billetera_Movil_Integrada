using System;

namespace Desafio_Estructura
{
    // Una Transaccion es una operación ya aceptada por el sistema (pago, consulta o reversa).
    // La crea PuntoDeCobro después de validar la SolicitudOperacion.
    // Es el dato que guardan las estructuras.
    public class Transaccion
    {
        //Atributos fijos
        public string Codigo { get; } // identificador único generado
        public DateTime FechaHoraLlegada { get; } // hora en que se recibió, puesta por el reloj
        public TipoOperacion Tipo { get; } // Pago, Consulta o Reversa
        public string CodigoReferencia { get; } // solo reversa y consulta: pago al que se refieren; null en los pagos


        // Atributos cambiantes: solo la lógica los actualiza (la interfaz únicamente los lee)
        public MedioPago Medio { get; internal set; } // Efectivo, Yape, Plin, SIP o Tarjeta
        public string Pagador { get; internal set; } // celular o DNI; en reversa/consulta se copia del pago original
        public decimal Monto { get; internal set; } // en una reversa queda negativo
        public EstadoOperacion Estado { get; internal set; } // incluye Cancelada y EnRevision
        public int Reintentos { get; internal set; } // veces que se reintentó confirmar sin señal (máximo 3)
        public DateTime? FechaHoraInicioAtencion { get; internal set; } // hora en que salió de la cola; null mientras espera
        public string MotivoRechazo { get; internal set; } // explicación si quedó Rechazada; null en los demás casos
        public Venta? Venta { get; }
        public string Autor { get; }
        public string AtendidoPor { get; internal set; } = "";
        public string CanceladoPor { get; internal set; } = "";
        public string MotivoRevision { get; internal set; } = "";
        public int ReintentosCiclo { get; internal set; }
        public DateTime? FechaHoraReaprobacion { get; internal set; }
        public DateTime? FechaHoraUltimaAtencion { get; internal set; }


        // Constructor: recibe los datos fijos y copia los datos de la solicitud. Inicializa el estado en EnCola.
        public Transaccion(string codigo, DateTime fechaHoraLlegada, SolicitudOperacion solicitud)
        {
            if (solicitud == null)
                throw new ArgumentNullException(nameof(solicitud));

            //Asignación de los atributos fijos
            Codigo = codigo;
            FechaHoraLlegada = fechaHoraLlegada;
            Tipo = solicitud.Tipo;
            CodigoReferencia = solicitud.CodigoReferencia;
            Venta = solicitud.Venta;
            Autor = solicitud.Autor;

            // Datos copiados de la solicitud
            Medio = solicitud.Medio;
            Pagador = solicitud.Pagador;
            Monto = solicitud.Monto;

            // Estado inicial: toda operación nace esperando en la cola
            Estado = EstadoOperacion.EnCola;
            Reintentos = 0;
        }

        // Tiempo de espera en cola: desde que llegó hasta que empezó a atenderse.
        // Devuelve null si todavía no se atiende.
        public TimeSpan? Espera
        {
            get
            {
                if (!FechaHoraInicioAtencion.HasValue) return null;
                return FechaHoraInicioAtencion.Value - FechaHoraLlegada;
            }
        }

        
        public override string ToString()
        {
            return Codigo + " | " + Tipo + " | " + Medio + " | S/ " + Monto.ToString("F2") + " | " + Estado;
        }
    }
}
