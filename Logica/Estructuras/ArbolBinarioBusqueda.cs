using System;
using System.Collections.Generic;

namespace Desafio_Estructura
{
    // Índice manual por código. Menores a la izquierda y mayores a la derecha.
    // Basado en el ABB y la búsqueda dirigida de las semanas 12 y 13.
    // Se usa iteración para evitar llamadas recursivas profundas con códigos consecutivos.
    // Insertar y buscar cuestan O(h): O(log n) con altura logarítmica, O(n) si degenera.
    public class ArbolBinarioBusqueda
    {
        private NodoArbol? raiz;
        public int Cantidad { get; private set; }

        public bool EstaVacio() => raiz == null;

        // Devuelve false si el código ya existe, sin reemplazar la transacción.
        // El código almacenado no se recorta ni se convierte a un número.
        public bool Insertar(Transaccion transaccion)
        {
            if (transaccion == null)
                throw new ArgumentNullException(nameof(transaccion));
            if (string.IsNullOrWhiteSpace(transaccion.Codigo))
                throw new ArgumentException("La transacción debe tener un código.", nameof(transaccion));

            if (raiz == null)
            {
                raiz = new NodoArbol(transaccion);
                Cantidad++;
                return true;
            }

            NodoArbol actual = raiz;
            while (true)
            {
                int comparacion = string.Compare(
                    transaccion.Codigo, actual.Codigo, StringComparison.OrdinalIgnoreCase);

                if (comparacion == 0)
                    return false;

                if (comparacion < 0)
                {
                    if (actual.Izquierda == null)
                    {
                        actual.Izquierda = new NodoArbol(transaccion);
                        Cantidad++;
                        return true;
                    }
                    actual = actual.Izquierda;
                }
                else
                {
                    if (actual.Derecha == null)
                    {
                        actual.Derecha = new NodoArbol(transaccion);
                        Cantidad++;
                        return true;
                    }
                    actual = actual.Derecha;
                }
            }
        }

        // Sigue una sola rama según la comparación, no recorre todos los nodos.
        // Mantiene el contrato existente: cuando devuelve false, la salida es null.
        public bool Buscar(string? codigo, out Transaccion transaccion)
        {
            transaccion = null!;
            if (string.IsNullOrWhiteSpace(codigo))
                return false;

            string buscado = codigo.Trim();
            NodoArbol? actual = raiz;
            while (actual != null)
            {
                int comparacion = string.Compare(
                    buscado, actual.Codigo, StringComparison.OrdinalIgnoreCase);

                if (comparacion == 0)
                {
                    transaccion = actual.Dato;
                    return true;
                }

                actual = comparacion < 0 ? actual.Izquierda : actual.Derecha;
            }
            return false;
        }

        // Recorrido INORDEN (izquierda, raíz, derecha): entrega las operaciones
        // ordenadas por código, de menor a mayor. Es iterativo y usa la Pila manual
        // del proyecto: con códigos consecutivos el árbol crece hacia la derecha y
        // una recursión profunda podría desbordar la pila de llamadas. Cuesta O(n).
        // No modifica el árbol; devuelve las mismas referencias de Transaccion.
        public IEnumerable<Transaccion> RecorridoInorden()
        {
            var pendientes = new Pila<NodoArbol>();
            NodoArbol? actual = raiz;

            while (actual != null || !pendientes.EstaVacia())
            {
                // Baja por la rama izquierda guardando los nodos que faltan por visitar.
                while (actual != null)
                {
                    pendientes.Push(actual);
                    actual = actual.Izquierda;
                }

                // Visita el nodo más a la izquierda pendiente y continúa por su derecha.
                pendientes.Pop(out NodoArbol nodo);
                yield return nodo.Dato;
                actual = nodo.Derecha;
            }
        }
    }
}
