using System;

namespace Desafio_Estructura
{
    // Genera códigos únicos y consecutivos para cada operación (OP-0001, OP-0002...).
    // Lo usa PuntoDeCobro
    public class GeneradorCodigos
    {
        private readonly string prefijo; 
        private int contador; // último número generado

        public GeneradorCodigos(string prefijo = "OP-")
        {
            this.prefijo = prefijo;
            contador = 0;
        }

        // Devuelve el siguiente código: suma 1 al contador y lo da con 4 dígitos
        public string Siguiente()
        {
            contador++;
            return prefijo + contador.ToString("D4");   // 1: OP-0001
        }
    }
}
