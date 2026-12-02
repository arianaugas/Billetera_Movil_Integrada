using System.Collections.Generic;

namespace Desafio_Estructura
{
    public interface IPuntoDeCobro
    {
        Resultado Recibir(SolicitudOperacion solicitud);
        Resultado ConsultarPorCodigo(string codigo); // lectura inmediata: no registra ni encola
        Resultado CancelarSolicitud(string codigo); // EnCola o EnRevision, sin borrar registro
        Resultado AtenderSiguiente();
        List<Resultado> ProcesarReintentos();      // una vuelta de la lista circular

        IEnumerable<Transaccion> VerCola();
        IEnumerable<Transaccion> VerPendientes();
        IEnumerable<Transaccion> VerHistorialAdelante();
        IEnumerable<Transaccion> VerHistorialAtras();
        IEnumerable<Transaccion> VerPila();        // del tope a la base

        Indicadores ObtenerIndicadores();
    }
}
