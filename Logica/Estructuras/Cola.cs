using System;
using System.Collections.Generic;

namespace Desafio_Estructura
{
    //clase cola
    public class Cola<T>
    {
        private Nodo<T> frente; //nodo superior
        private Nodo<T> final; //nodo final
        private int contador;
        private readonly int capacidadMax;

        public Cola(int capacidadMax = 0)//capacidad por defecto 0 (sin limite)
        {
            this.capacidadMax = capacidadMax;
            frente = null;
            final = null;
            contador = 0;
        }

        public bool SinLimite => capacidadMax == 0;

        public bool EstaVacia()
        {
            return frente == null;
        }

        public bool EstaLlena()
        {
            if (SinLimite)//si no tiene limite nunca estará llena
                return false;

            return contador >= capacidadMax;
        }

        //Encolamos un dato (agregamos al final)
        public bool Enqueue(T dato)
        {
            if (EstaLlena())
                return false;

            Nodo<T> nuevo = new Nodo<T>(dato);
            EncolarNodoPreparado(nuevo);
            return true;
        }

        // Solo nodos nuevos y desligados; capacidad validada antes del compromiso.
        internal void EncolarNodoPreparado(Nodo<T> nuevo)
        {
            if (EstaVacia())
            {//si esta vacia el frente y final apuntan al mismo nodo
                frente = nuevo;
                final = nuevo;
            }
            else
            {//encolamos (agregamos el nodo al final)
                final.Siguiente = nuevo;
                final = nuevo;
            }

            contador++;
        }
        internal bool VerFrente(out T dato)
        {
            dato = default!;
            if (frente == null) return false;
            dato = frente.Dato;
            return true;
        }

        //desencolamos (eliminamos el primer nodo - el frente)
        public bool Dequeue(out T dato) //devolveremos el dato eliminado
        {
            dato = default(T);//inicializamos el dato por defecto

            if (EstaVacia())
                return false;

            dato = frente.Dato;//obtenemos el dato a eliminar (EL PRIMERO)

            Nodo<T> temporal = frente;//Guardamos en una variable para eliminar las referencias luego
            frente = frente.Siguiente;//avanzamos al siguiente nodo, el q estaba antes del frente
            temporal.Siguiente = null; //desreferenciamos el nodo eliminado

            contador--;

            if (frente == null)//si solo hubo un nodo y ahora no hay ninguno
                final = null;//actualizamos el final tmbn

            return true;
        }

        // En Cola<T>: recorre del frente al final
        public IEnumerable<T> Recorrer()
        {
            Nodo<T> actual = frente;
            while (actual != null)
            {
                yield return actual.Dato;
                actual = actual.Siguiente;
            }
        }
    }

}
