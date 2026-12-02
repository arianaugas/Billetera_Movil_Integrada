using System;
using System.Collections.Generic;
using System.Text;

namespace Desafio_Estructura
{
    // Lista de vértices y listas de aristas manuales, como el ejercicio de Semana 14.
    // Red no dirigida: cada conexión se representa mediante dos aristas coherentes.
    internal sealed class GrafoAgencias
    {
        private sealed class Vertice
        {
            internal readonly string Codigo, Nombre;
            internal Vertice? Siguiente, Predecesor;
            internal Arista? PrimeraArista;
            internal long Distancia;
            internal bool Visitado;
            internal Vertice(string codigo, string nombre) { Codigo = codigo; Nombre = nombre; }
        }
        private sealed class Arista
        {
            internal readonly Vertice Destino;
            internal int TiempoMs;
            internal bool Disponible = true;
            internal Arista? Siguiente;
            internal Arista(Vertice destino, int tiempoMs) { Destino = destino; TiempoMs = tiempoMs; }
        }
        private Vertice? primero, ultimo;
        private int cantidad;
        internal const int MaxTiempoMs = 1000000;

        private Vertice Obtener(string codigo)
        {
            for (Vertice? v = primero; v != null; v = v.Siguiente)
                if (string.Equals(v.Codigo, codigo?.Trim(), StringComparison.OrdinalIgnoreCase)) return v;
            throw new ArgumentException("Agencia inexistente: " + codigo);
        }
        private static Arista? BuscarArista(Vertice origen, Vertice destino)
        {
            for (Arista? a = origen.PrimeraArista; a != null; a = a.Siguiente)
                if (a.Destino == destino) return a;
            return null;
        }
        internal void AgregarAgencia(string codigo, string nombre)
        {
            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("Código y nombre de agencia obligatorios.");
            string clave = codigo.Trim().ToUpperInvariant();
            for (Vertice? v = primero; v != null; v = v.Siguiente)
                if (v.Codigo == clave) throw new ArgumentException("La agencia ya existe.");
            int nuevoTotal = checked(cantidad + 1);
            var nuevo = new Vertice(clave, nombre.Trim());
            if (ultimo == null) primero = nuevo;
            else ultimo.Siguiente = nuevo;
            ultimo = nuevo; cantidad = nuevoTotal;
        }
        private static void ValidarTiempo(int tiempoMs)
        {
            if (tiempoMs < 1 || tiempoMs > MaxTiempoMs)
                throw new ArgumentException("El tiempo debe estar entre 1 y 1.000.000 ms.");
        }
        internal void Conectar(string origen, string destino, int tiempoMs)
        {
            ValidarTiempo(tiempoMs);
            Vertice a = Obtener(origen), b = Obtener(destino);
            if (a == b) throw new ArgumentException("No se permiten conexiones de una agencia consigo misma.");
            if (BuscarArista(a, b) != null || BuscarArista(b, a) != null)
                throw new ArgumentException("La conexión ya existe.");
            // Preparar ambas antes de enlazar: nunca queda media conexión.
            var ida = new Arista(b, tiempoMs) { Siguiente = a.PrimeraArista };
            var vuelta = new Arista(a, tiempoMs) { Siguiente = b.PrimeraArista };
            a.PrimeraArista = ida; b.PrimeraArista = vuelta;
        }
        internal void ConfigurarConexion(string origen, string destino, int tiempoMs, bool disponible)
        {
            ValidarTiempo(tiempoMs);
            Vertice a = Obtener(origen), b = Obtener(destino);
            Arista ida = BuscarArista(a, b) ?? throw new ArgumentException("La conexión no existe.");
            Arista vuelta = BuscarArista(b, a) ?? throw new InvalidOperationException("Falta la conexión inversa.");
            ida.TiempoMs = vuelta.TiempoMs = tiempoMs;
            ida.Disponible = vuelta.Disponible = disponible;
        }
        internal IEnumerable<AgenciaRed> Agencias()
        {
            for (Vertice? v = primero; v != null; v = v.Siguiente)
                yield return new AgenciaRed(v.Codigo, v.Nombre);
        }
        internal IEnumerable<ConexionRed> Conexiones()
        {
            for (Vertice? v = primero; v != null; v = v.Siguiente)
                for (Arista? a = v.PrimeraArista; a != null; a = a.Siguiente)
                    if (string.CompareOrdinal(v.Codigo, a.Destino.Codigo) < 0)
                        yield return new ConexionRed(v.Codigo, a.Destino.Codigo, a.TiempoMs, a.Disponible);
        }
        internal RutaRed CalcularRuta(string origen, string destino)
        {
            Vertice inicio = Obtener(origen), fin = Obtener(destino);
            for (Vertice? v = primero; v != null; v = v.Siguiente)
            { v.Distancia = long.MaxValue; v.Visitado = false; v.Predecesor = null; }
            inicio.Distancia = 0;
            while (true)
            {
                Vertice? minimo = null;
                // Selección lineal del mínimo no visitado: no se oculta en una biblioteca.
                for (Vertice? v = primero; v != null; v = v.Siguiente)
                    if (!v.Visitado && v.Distancia != long.MaxValue &&
                        (minimo == null || v.Distancia < minimo.Distancia)) minimo = v;
                if (minimo == null) break; // Los restantes son inalcanzables; no sumar infinito.
                minimo.Visitado = true;
                if (minimo == fin) break;
                for (Arista? a = minimo.PrimeraArista; a != null; a = a.Siguiente)
                {
                    if (!a.Disponible || a.Destino.Visitado) continue;
                    long candidato = checked(minimo.Distancia + a.TiempoMs);
                    if (candidato < a.Destino.Distancia)
                    { a.Destino.Distancia = candidato; a.Destino.Predecesor = minimo; }
                }
            }
            if (fin.Distancia == long.MaxValue) return new RutaRed(false, "", null);
            var camino = new Pila<string>();
            int pasos = 0;
            for (Vertice? v = fin; v != null; v = v.Predecesor)
            {
                if (++pasos > cantidad) throw new InvalidOperationException("Predecesores cíclicos.");
                camino.Push(v.Codigo);
            }
            var texto = new StringBuilder();
            while (camino.Pop(out string codigo))
            {
                if (texto.Length > 0) texto.Append(" → ");
                texto.Append(codigo);
            }
            return new RutaRed(true, texto.ToString(), fin.Distancia);
        }
    }
}
