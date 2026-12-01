using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio_Estructura
{
    // Contrato que debe cumplir cualquier reloj del sistema: poder decir qué hora es.
    // PuntoDeCobro solo conoce esta interfaz, así que puede usar el reloj real (RelojSistema)
    // o uno simulado (RelojSimulado) sin cambiar su código.
    public interface IReloj
    {
        DateTime Ahora();
    }

    //Devuelve la hora del sistema
    public class RelojSistema : IReloj
    {
        public DateTime Ahora()
        {
            return DateTime.Now;
        }
    }
}
