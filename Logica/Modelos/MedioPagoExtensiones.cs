using System;


namespace Desafio_Estructura
{

    // Tipos de medios de pago que acepta el sistema
    public enum MedioPago
    {
        Efectivo,
        Yape,
        Plin,
        SIP,
        Tarjeta
    }

    public static class MedioPagoExtensiones
    {
        // Billeteras digitales: les aplican el tope de S/ 500 y el límite diario
        public static bool EsBilletera(this MedioPago medio)
        {
            return medio == MedioPago.Yape || medio == MedioPago.Plin || medio == MedioPago.SIP;
        }

        // Todo menos efectivo necesita confirmación con conexión
        public static bool RequiereConexion(this MedioPago medio)
        {
            return medio != MedioPago.Efectivo;
        }
    }
}
