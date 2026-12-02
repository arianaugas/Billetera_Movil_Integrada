using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio_Estructura
{
    // Resumen del estado del punto de cobro. La interfaz solo lo lee.
    public class Indicadores
    {
        public int TotalOperaciones { get; internal set; }
        public int Pagos { get; internal set; }
        public int Consultas { get; internal set; } // consultas 
        public int Reversas { get; internal set; } // reversas aplicadas
        public int PorAtender { get; internal set; } // en la cola
        public int Confirmados { get; internal set; } // pagos Completados
        public int Revertidos { get; internal set; } // pagos Revertida
        public int Pendientes { get; internal set; } // en la lista circular
        public int EnRevision { get; internal set; }
        public int Rechazadas { get; internal set; }// pagos Rechazados
        public int OperacionesConReintentos { get; internal set; }
        public int ReintentosTotales { get; internal set; }
        public double EsperaPromedioSegundos { get; internal set; }
        public double EsperaMaximaSegundos { get; internal set; }
        public int EsperasMayoresAUnMinuto { get; internal set; }
    }
}
