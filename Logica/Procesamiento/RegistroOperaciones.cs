using System;
using System.Collections.Generic;


namespace Desafio_Estructura
{
    //Registro de que almacena todas las transacciones que se han recibido, para poder buscar por código y calcular acumulados diarios.
    public class RegistroOperaciones
    {
        //Creamos una lista enlazada simple para almacenar las transacciones en el orden en que se recibieron
        private ListaEnlazada<Transaccion> lista = new ListaEnlazada<Transaccion>();
        // El árbol se AGREGA como índice por código; la lista sigue siendo el registro.
        private readonly ArbolBinarioBusqueda indicePorCodigo = new ArbolBinarioBusqueda();

        public DateTime? UltimaLlegada { get; private set; } // hora de llegada de la última operación registrada


        // Indexa una sola vez al registrar, conserva la lista y actualiza la hora.
        public void Agregar(Transaccion transaccion)
        {
            if (transaccion == null)
                throw new ArgumentNullException(nameof(transaccion));

            // Un duplicado no debe agregarse a la lista ni alterar UltimaLlegada.
            // Las claves nulas/blancas también se rechazan antes de cambiar la lista.
            if (!indicePorCodigo.Insertar(transaccion))
                throw new InvalidOperationException("Ya existe una operación con el código " + transaccion.Codigo + ".");

            lista.AgregarAlFinal(transaccion);
            UltimaLlegada = transaccion.FechaHoraLlegada;
        }

        // Busca por código. Ignora mayúsculas y espacios porque el código de referencia lo digita el cajero
        public bool BuscarPorCodigo(string codigo, out Transaccion transaccion)//devolvemos la tran
        {
            return indicePorCodigo.Buscar(codigo, out transaccion);
        }

        // Validaciones de unicidad y preexistencia
        public bool ExisteCodigo(string codigo)
        {
            Transaccion encontrada;
            return BuscarPorCodigo(codigo, out encontrada);
        }

        // V5: suma lo que el pagador ya completó ese día en billeteras digitales.
        // No hay contador aparte: las Revertidas y las Pendientes no suman porque su Estado ya cambió.
        public decimal AcumuladoDiario(string pagador, DateTime fecha)
        {
            decimal total = 0m;

            foreach (Transaccion t in lista.Recorrer())
            {
                if (t.Tipo == TipoOperacion.Pago
                    && t.Estado == EstadoOperacion.Completada
                    && t.Medio.EsBilletera()
                    && t.Pagador == pagador
                    && t.FechaHoraLlegada.Date == fecha.Date)
                {
                    total += t.Monto;
                }
            }
            return total;
        }

        // Recorrido sin modificar, para la pestaña de registro
        public IEnumerable<Transaccion> Recorrer()
        {
            return lista.Recorrer();
        }

        // Operaciones ordenadas por código (recorrido inorden del ABB). La lista
        // anterior, Recorrer(), sigue entregando el orden de llegada.
        public IEnumerable<Transaccion> RecorrerPorCodigo()
        {
            return indicePorCodigo.RecorridoInorden();
        }
    }
}
