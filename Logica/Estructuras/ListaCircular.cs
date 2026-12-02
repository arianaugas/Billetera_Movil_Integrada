using System;
using System.Collections.Generic;

namespace Desafio_Estructura
{
    // Lista enlazada circular simple: el último nodo apunta al primero (no hay null al final).
    // Guarda un cursor para recorrerla "por vueltas", como en los reintentos de pago.
    public class ListaCircular<T>
    {
        private Nodo<T> ultimo;    // último nodo; ultimo.Siguiente es el primero
        private Nodo<T> actual;    // cursor: el nodo que toca visitar
        private Nodo<T> anterior;  // nodo previo al cursor (permite retirar en O(1) sin buscarlo)

        public int Cantidad { get; private set; } = 0;

        public bool EstaVacia() => ultimo == null;

        // Inserta al final del ciclo. O(1)
        public void AgregarAlFinal(T valor)
        {
            Nodo<T> nuevo = new Nodo<T>(valor);
            AgregarNodoPreparado(nuevo);
        }

        // Preparación externa del nodo; conserva los mismos enlaces y cursor del algoritmo.
        internal void AgregarNodoPreparado(Nodo<T> nuevo)
        {
            if (EstaVacia())
            {
                nuevo.Siguiente = nuevo;   // se apunta a sí mismo: ciclo de un solo nodo
                ultimo = nuevo;
                actual = nuevo;            // el cursor empieza en el único nodo
                anterior = nuevo;
            }
            else
            {
                Nodo<T> viejoUltimo = ultimo;

                nuevo.Siguiente = ultimo.Siguiente;  // el nuevo apunta al primero
                ultimo.Siguiente = nuevo;            // el viejo último apunta al nuevo
                ultimo = nuevo;

                // si el cursor estaba en el primer nodo, ahora su anterior es el nodo nuevo
                if (anterior == viejoUltimo)
                    anterior = nuevo;
            }
            Cantidad++;
        }

        // Devuelve el dato bajo el cursor sin moverlo ni retirarlo.
        public bool VerActual(out T dato)
        {
            dato = default(T);
            if (EstaVacia()) return false;

            dato = actual.Dato;
            return true;
        }

        // Mueve el cursor al siguiente nodo (si llega al último, vuelve al primero). O(1)
        public void Avanzar()
        {
            if (EstaVacia()) return;

            anterior = actual;
            actual = actual.Siguiente;
        }

        // Retira el nodo bajo el cursor y lo devuelve; el cursor pasa al siguiente. O(1)
        public bool RetirarActual(out T dato)
        {
            dato = default(T);
            if (EstaVacia()) return false;

            dato = actual.Dato;

            if (Cantidad == 1)
            {
                actual.Siguiente = null;   // rompe el ciclo
                ultimo = null;
                actual = null;
                anterior = null;
            }
            else
            {
                Nodo<T> retirado = actual;

                anterior.Siguiente = retirado.Siguiente;  // el anterior "salta" al retirado

                if (retirado == ultimo)
                    ultimo = anterior;

                actual = retirado.Siguiente;   // el cursor continúa en el siguiente
                retirado.Siguiente = null;     // desreferenciamos
            }
            Cantidad--;
            return true;
        }

        // Recorre UNA sola vuelta desde el primer nodo, sin mover el cursor.
        public IEnumerable<T> Recorrer()
        {
            if (EstaVacia()) yield break;

            Nodo<T> nodo = ultimo.Siguiente;        // el primero
            for (int i = 0; i < Cantidad; i++)      // parada explícita: evita el bucle infinito
            {
                yield return nodo.Dato;
                nodo = nodo.Siguiente;
            }
        }

    }
}
