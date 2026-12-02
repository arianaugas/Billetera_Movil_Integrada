using System;
using System.Collections.Generic;


namespace Desafio_Estructura
{

    public class ListaDoblementeEnlazada<T>
    {
        private NodoDoble<T> cabeza;
        private NodoDoble<T> cola;
        public int Cantidad { get; private set; } = 0;

        public bool EstaVacia() => cabeza == null;
        //AgregarAlFinal (ahora sí O(1), gracias a cola)
        public void AgregarAlFinal(T valor)
        {
            //creamos un nuevo nodo con el valor
            NodoDoble<T> nuevoNodo = new NodoDoble<T>(valor);
            AgregarNodoPreparado(nuevoNodo);
        }

        // Nodo nuevo preparado antes de comprometer una operación comercial.
        internal void AgregarNodoPreparado(NodoDoble<T> nuevoNodo)
        {
            if (EstaVacia())
            {
                //si solo hay un elemento la cabeza y la cola son lo mismo
                cabeza = nuevoNodo;
                cola = nuevoNodo;
            }
            else
            {
                //la referencia (el enlace) del nuevo nodo será hacia la cola, es decir, el nodo se
                //posiciona al final de la cola
                nuevoNodo.Anterior = cola;// el nuevo nodo mira hacia atrás, a la vieja cola

                //la referencia (el enlace) al sigte nodo de la cola será al nuevo nodo
                //el nodo se posiciona al final de la cola
                cola.Siguiente = nuevoNodo;// la vieja cola apunta hacia adelante, al nuevo nodo

                cola = nuevoNodo;// el nuevo nodo ahora ES la cola
            }
            Cantidad++;
        }
        // En ListaDoblementeEnlazada<T>: los dos sentidos del historial
        public IEnumerable<T> Recorrer()
        {
            NodoDoble<T> actual = cabeza;
            while (actual != null)
            {
                yield return actual.Dato;
                actual = actual.Siguiente;
            }
        }

        public IEnumerable<T> RecorrerInverso()
        {
            NodoDoble<T> actual = cola;
            while (actual != null)
            {
                yield return actual.Dato;
                actual = actual.Anterior;
            }
        }

    }
}
