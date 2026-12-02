using System;

namespace Desafio_Estructura
{
    public enum TipoOperacion
    {
        Pago, //cobro de dinero
        Consulta,//verificar el estado de un pago anterior
        Reversa //anular un pago anterior
    }
}
