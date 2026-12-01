using System;
using System.Collections.Generic;

namespace Desafio_Estructura
{
    public class Pila<T>
    {
        private Nodo<T> cima;//la cima es el último nodo
        private int contador;
        private readonly int capacidadMax;
        internal int Cantidad => contador;

        public Pila(int capacidadMax = 0)//capacidad max por defecto 0 (sin limite)
        {
            this.capacidadMax = capacidadMax;
            cima = null;
            contador = 0;
        }

        public bool SinLimite => capacidadMax == 0;

        public bool EstaVacia()
        {
            return cima == null;
        }

        public bool EstaLlena()
        {
            if (SinLimite) return false;//si no tiene limite nunca estará llena
            return contador >= capacidadMax;
        }

        //Empujamos un dato (Agregamos al final del último nodo)
        public bool Push(T dato)
        {
            if (EstaLlena()) return false;

            Nodo<T> nuevo = new Nodo<T>(dato);//creamos el nuevo nodo
            ApilarNodoPreparado(nuevo);
            return true;
        }
        // El coordinador comprueba capacidad y prepara un nodo exclusivo antes de aplicar.
        internal void ApilarNodoPreparado(Nodo<T> nuevo)
        {
            nuevo.Siguiente = cima;//enlazamos el nuevo nodo a la ant cima
            cima = nuevo;//nueva cima
            contador++;
        }

        //Desapilamos un nodo
        public bool Pop(out T dato)//lo devolvemos
        {
            dato = default(T);//inicializamos el dato con el dato por defecto del nodo

            if (EstaVacia()) return false;

            dato = cima.Dato;//guardamos el dato 

            Nodo<T> temp = cima; //guardamos la cima para desreferenciar luego

            cima = cima.Siguiente;//la nueva cima es la siguiente (la q estaba antes)
            temp.Siguiente = null;//desreferenciamos
            contador--;
            return true;
        }

        //obtenemos la cima
        public bool Top(out T dato)
        {
            dato = default(T);
            if (EstaVacia()) return false;
            dato = cima.Dato;
            return true;
        }

        public IEnumerable<T> Recorrer()
        {
            Nodo<T> actual = cima;
            while (actual != null)
            {
                yield return actual.Dato;
                actual = actual.Siguiente;
            }
        }

    }
}
