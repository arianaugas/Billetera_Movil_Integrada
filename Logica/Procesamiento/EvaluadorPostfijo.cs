using System;

namespace Desafio_Estructura
{
    // Evalúa una expresión postfija (separada por espacios) usando una pila.
    // Devuelve true si el resultado final es distinto de 0 (verdadero).
    // Operadores: > < >= <= (comparan) y Y O (lógicos). Los operandos son números.
    public class EvaluadorPostfijo
    {
        public bool Evaluar(string expresion)
        {
            if (string.IsNullOrWhiteSpace(expresion))
                throw new ArgumentException("La expresión está vacía.");

            Pila<decimal> pila = new Pila<decimal>();
            string[] tokens = expresion.Split(' '); // cada token: número u operador

            foreach (string token in tokens)
            {
                if (token == "") continue; // ignora espacios dobles

                decimal valor;
                if (decimal.TryParse(token, out valor))
                {
                    pila.Push(valor); // es un número: se apila
                }
                else
                {
                    // es un operador: saca dos operandos (primero el derecho) y apila el resultado
                    decimal b, a;
                    if (!pila.Pop(out b) || !pila.Pop(out a))
                        throw new InvalidOperationException("Expresión postfija mal formada.");

                    pila.Push(Aplicar(token, a, b));
                }
            }

            decimal final;
            if (!pila.Pop(out final) || !pila.EstaVacia())
                throw new InvalidOperationException("Expresión postfija mal formada.");

            return final != 0m;
        }

        // Aplica un operador a dos operandos. Devuelve 1 (verdadero) o 0 (falso)
        private static decimal Aplicar(string operador, decimal a, decimal b)
        {
            if (operador == ">") return a > b ? 1m : 0m;
            if (operador == "<") return a < b ? 1m : 0m;
            if (operador == ">=") return a >= b ? 1m : 0m;
            if (operador == "<=") return a <= b ? 1m : 0m;
            if (operador == "Y") return (a != 0m && b != 0m) ? 1m : 0m;
            if (operador == "O") return (a != 0m || b != 0m) ? 1m : 0m;

            throw new InvalidOperationException("Operador no reconocido: " + operador);
        }
    }
}