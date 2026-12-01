using System;


namespace Desafio_Estructura
{
    // indica si hay señal al intentar confirmar un pago digital.
    // PuntoDeCobro solo conoce esta interfaz, así que la conexión real o simulada es intercambiable.
    public interface IConexion
    {
        bool HayConexion(Transaccion transaccion);   // true = hay señal para confirmar esta operación
    }

    // Conexión simulada con un interruptor que controla el usuario
    // Sirve para reproducir las caídas de señal observadas en el campo.
    public class ConexionManual : IConexion
    {
        public bool Disponible { get; set; } = true;   // true = hay señal; false = sin señal (empieza con señal)

        public bool HayConexion(Transaccion transaccion)
        {
            return Disponible;   // en modo manual no importa de qué operación se trate
        }
    }
}
