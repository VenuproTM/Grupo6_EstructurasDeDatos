using System;
using System.Collections.Generic;
using ComercialAndina.ComercialAndina.Models;

namespace ComercialAndina.ComercialAndina.Estructuras
{
    /// <summary>
    /// Implementa una lista enlazada simple para almacenar y administrar ventas.
    /// Permite agregar, buscar, consultar, ordenar y combinar ventas.
    /// </summary>
    public sealed class ListaEnlazadaVentas
    {
        private sealed class Nodo
        {
            public Venta Valor { get; }

            public Nodo Siguiente { get; set; }

            public Nodo(Venta valor)
            {
                Valor = valor;
            }
        }

        private Nodo cabeza;
        private Nodo cola;

        public int Cantidad { get; private set; }

        /// <summary>
        /// Agrega una venta al final de la lista.
        /// No permite ventas nulas ni códigos duplicados.
        /// </summary>
        public void Agregar(Venta venta)
        {
            if (venta == null)
                throw new ArgumentNullException(nameof(venta));

            if (Buscar(venta.CodigoOperacion) != null)
                throw new InvalidOperationException(
                    "El código de operación ya existe en la lista.");

            Nodo nuevo = new Nodo(venta);

            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                cola.Siguiente = nuevo;
            }

            cola = nuevo;
            Cantidad++;
        }

        /// <summary>
        /// Busca una venta mediante su código de operación.
        /// </summary>
        public Venta Buscar(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return null;

            Nodo actual = cabeza;

            while (actual != null)
            {
                if (string.Equals(
                    actual.Valor.CodigoOperacion,
                    codigo.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return actual.Valor;
                }

                actual = actual.Siguiente;
            }

            return null;
        }

        /// <summary>
        /// Obtiene todas las ventas conservando el orden actual.
        /// </summary>
        public List<Venta> ObtenerTodas()
        {
            List<Venta> resultado = new List<Venta>();

            Nodo actual = cabeza;

            while (actual != null)
            {
                resultado.Add(actual.Valor);
                actual = actual.Siguiente;
            }

            return resultado;
        }

        /// <summary>
        /// Ordena las ventas por código de operación ascendente.
        /// Reorganiza los enlaces sin crear nuevos nodos.
        /// </summary>
        public void OrdenarPorCodigo()
        {
            Nodo ordenada = null;
            Nodo actual = cabeza;

            while (actual != null)
            {
                Nodo siguiente = actual.Siguiente;

                if (ordenada == null ||
                    CompararCodigos(
                        actual.Valor.CodigoOperacion,
                        ordenada.Valor.CodigoOperacion) < 0)
                {
                    actual.Siguiente = ordenada;
                    ordenada = actual;
                }
                else
                {
                    Nodo posicion = ordenada;

                    while (posicion.Siguiente != null &&
                           CompararCodigos(
                               posicion.Siguiente.Valor.CodigoOperacion,
                               actual.Valor.CodigoOperacion) <= 0)
                    {
                        posicion = posicion.Siguiente;
                    }

                    actual.Siguiente = posicion.Siguiente;
                    posicion.Siguiente = actual;
                }

                actual = siguiente;
            }

            cabeza = ordenada;

            // Actualizar la referencia al último nodo.
            cola = cabeza;

            if (cola != null)
            {
                while (cola.Siguiente != null)
                    cola = cola.Siguiente;
            }
        }

        /// <summary>
        /// Combina dos listas en una nueva lista ordenada.
        /// Las listas originales permanecen intactas.
        /// </summary>
        public static ListaEnlazadaVentas Mezclar(
            ListaEnlazadaVentas primera,
            ListaEnlazadaVentas segunda)
        {
            if (primera == null)
                throw new ArgumentNullException(nameof(primera));

            if (segunda == null)
                throw new ArgumentNullException(nameof(segunda));

            ListaEnlazadaVentas resultado =
                new ListaEnlazadaVentas();

            Nodo actual = primera.cabeza;

            while (actual != null)
            {
                resultado.Agregar(actual.Valor);
                actual = actual.Siguiente;
            }

            actual = segunda.cabeza;

            while (actual != null)
            {
                resultado.Agregar(actual.Valor);
                actual = actual.Siguiente;
            }

            resultado.OrdenarPorCodigo();

            return resultado;
        }

        /// <summary>
        /// Compara códigos ignorando mayúsculas y minúsculas.
        /// </summary>
        private static int CompararCodigos(
            string primero,
            string segundo)
        {
            return StringComparer.OrdinalIgnoreCase.Compare(
                primero,
                segundo);
        }
    }
}