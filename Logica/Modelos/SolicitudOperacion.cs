using System;

namespace Desafio_Estructura
{
    // Datos de entrada que el cajero registra en la interfaz (se guarda después como transaccion)
    // Todavía no es una operación: primero la valida PuntoDeCobro con validaciones 
    // Si pasa, se crea la Transaccion con su código y hora.
    public class SolicitudOperacion
    {
        public TipoOperacion Tipo { get; set; } // Pago, Consulta o Reversa 
        public MedioPago Medio { get; set; } // Efectivo, Yape, Plin, SIP o Tarjeta 
        public string Pagador { get; set; } //celular de 9 dígitos (empieza con 9) o DNI de 8 
        public decimal Monto { get; set; } // mayor a 0 y dentro del tope según medio de pago
        public string CodigoReferencia { get; set; } // solo en consulta y reversa, código del pago referido
        internal Venta? Venta { get; set; } // detalle congelado construido por la lógica
        internal string Autor { get; set; } = "Prototipo";
    }
}
