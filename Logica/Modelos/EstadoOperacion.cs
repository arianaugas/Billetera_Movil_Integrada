using System;

namespace Desafio_Estructura
{
    //Enum que representa los posibles estados de una operación de pago digital
    public enum EstadoOperacion
    {
        EnCola, // recibida, esperando turno
        Pendiente, // pago digital sin conexión, en la lista circular de reintentos
        Completada, // si todo salió bien
        Rechazada, //la opreción no se pudo completar
        Revertida, //la operación fue revertida
        Cancelada, // solicitud anulada antes de su atención; conserva su registro
        EnRevision // venta sin stock: nueva aprobación manual o cancelación
    }
}
