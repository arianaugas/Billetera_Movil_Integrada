using System;


namespace Desafio_Estructura
{
    public class NodoDoble<T>
    {
        public T Dato { get; set; }
        public NodoDoble<T> Anterior { get; set; }
        public NodoDoble<T> Siguiente { get; set; }

        public NodoDoble(T dato)
        {
            Dato = dato;
            Anterior = null;
            Siguiente = null;
        }
    }
}
