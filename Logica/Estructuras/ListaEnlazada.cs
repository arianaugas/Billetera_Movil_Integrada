using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio_Estructura
{
    public class ListaEnlazada<T>
    {
        private Nodo<T> cabeza; // el primer nodo de la lista
        public int Cantidad { get; private set; } = 0;
        private Nodo<T> ultimo; // el último nodo de la lista

        public bool EstaVacia()
        {
            return cabeza == null;
        }

        public void AgregarAlFinal(T valor)
        {
            Nodo<T> nuevoNodo = new Nodo<T>(valor);
            AgregarNodoPreparado(nuevoNodo);
        }

        // Solo lógica interna: nodo nuevo, desligado y no compartido con otra estructura.
        internal void AgregarNodoPreparado(Nodo<T> nuevoNodo)
        {
            if (EstaVacia())
            {
                cabeza = nuevoNodo;
                ultimo = nuevoNodo;
            }
            else
            {
                ultimo.Siguiente = nuevoNodo;   // sin recorrer la lista: O(1)
                ultimo = nuevoNodo;
            }
            Cantidad++;
        }
        public bool Eliminar(Func<T, bool> criterio)
        {
            Nodo<T>? anterior = null;
            Nodo<T>? actual = cabeza;
            while (actual != null)
            {
                if (criterio(actual.Dato))
                {
                    if (anterior == null) cabeza = actual.Siguiente;
                    else anterior.Siguiente = actual.Siguiente;
                    if (actual == ultimo) ultimo = anterior!;
                    actual.Siguiente = null!;
                    Cantidad--;
                    return true;
                }
                anterior = actual; actual = actual.Siguiente;
            }
            return false;
        }
        public bool Buscar(Func<T, bool> criterio, out T encontrado)
        {
            Nodo<T> actual = cabeza;
            while (actual != null)
            {
                if (criterio(actual.Dato))
                {
                    encontrado = actual.Dato;
                    return true;
                }
                actual = actual.Siguiente;
            }
            encontrado = default(T);
            return false;
        }



        public IEnumerable<T> Recorrer()
        {
            Nodo<T> actual = cabeza;
            while (actual != null)
            {
                yield return actual.Dato;
                actual = actual.Siguiente;
            }
        }
    }
}
