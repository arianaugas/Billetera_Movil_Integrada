namespace Desafio_Estructura
{
    // Nodo exclusivo del ABB: no modifica los nodos de listas, cola o pila.
    internal class NodoArbol
    {
        public Transaccion Dato { get; }
        public string Codigo => Dato.Codigo;
        public NodoArbol? Izquierda { get; set; }
        public NodoArbol? Derecha { get; set; }

        public NodoArbol(Transaccion dato)
        {
            // Se conserva la misma referencia: los cambios de estado son visibles.
            Dato = dato;
            Izquierda = null;
            Derecha = null;
        }
    }
}
