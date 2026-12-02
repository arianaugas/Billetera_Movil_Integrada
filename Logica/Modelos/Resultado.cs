using System;


namespace Desafio_Estructura
{
    // Respuesta que devuelve la lógica a la interfaz tras cada acción
    // (recibir, atender, reintentar). Indica si salió bien y, si no, qué regla falló.
    public class Resultado
    {
        public bool Exito { get; } // true si la acción salió bien; false si hubo error
        public string Regla { get; } // null si salió bien; nombre de la regla que falló si hubo error
        public string Mensaje { get; } // mensaje para mostrar en la interfaz, sea éxito o error
        public Transaccion Transaccion { get; } // operación involucrada; null si se rechazó antes de crearla

        // Constructor privado: se usan los métodos de fábrica Ok y Error
        private Resultado(bool exito, string regla, string mensaje, Transaccion transaccion)
        {
            Exito = exito;
            Regla = regla;
            Mensaje = mensaje;
            Transaccion = transaccion;
        }

        //Si la acción salió bien, devuelve un Resultado con Exito = true y Regla = null.
        public static Resultado Ok(string mensaje, Transaccion transaccion = null)
        {
            return new Resultado(true, null, mensaje, transaccion);
        }

        //Si la acción falló, devuelve un Resultado con Exito = false y Regla = nombre de la regla que falló.
        public static Resultado Error(string regla, string mensaje, Transaccion transaccion = null)
        {
            return new Resultado(false, regla, mensaje, transaccion);
        }
    }
}
