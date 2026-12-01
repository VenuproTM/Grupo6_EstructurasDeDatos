using System;
using ComercialAndina.ComercialAndina.Models;

namespace ComercialAndina.ComercialAndina.Estructuras
{
    /// <summary>
    /// Implementa un árbol binario de búsqueda para almacenar ventas
    /// y localizarlas mediante su código de operación.
    /// Los códigos menores se ubican a la izquierda
    /// y los códigos mayores a la derecha.
    /// </summary>
    public sealed class ArbolBinarioBusqueda
    {
        /// <summary>
        /// Representa un nodo del árbol.
        /// </summary>
        private sealed class Nodo
        {
            public Venta Valor { get; }

            public Nodo Izquierdo { get; set; }

            public Nodo Derecho { get; set; }

            public Nodo(Venta venta)
            {
                Valor = venta;
            }
        }

        // Nodo principal del árbol.
        private Nodo raiz;

        /// <summary>
        /// Inserta una venta según su código de operación.
        /// No permite códigos duplicados.
        /// </summary>
        public void Insertar(Venta venta)
        {
            if (venta == null)
                throw new ArgumentNullException(nameof(venta));

            // Si el árbol está vacío, la venta será la raíz.
            if (raiz == null)
            {
                raiz = new Nodo(venta);
                return;
            }

            Nodo actual = raiz;

            while (true)
            {
                int comparacion = string.Compare(
                    venta.CodigoOperacion,
                    actual.Valor.CodigoOperacion,
                    StringComparison.OrdinalIgnoreCase);

                if (comparacion == 0)
                {
                    throw new InvalidOperationException(
                        "El código de operación ya existe.");
                }

                if (comparacion < 0)
                {
                    if (actual.Izquierdo == null)
                    {
                        actual.Izquierdo = new Nodo(venta);
                        return;
                    }

                    actual = actual.Izquierdo;
                }
                else
                {
                    if (actual.Derecho == null)
                    {
                        actual.Derecho = new Nodo(venta);
                        return;
                    }

                    actual = actual.Derecho;
                }
            }
        }

        /// <summary>
        /// Busca una venta por su código de operación.
        /// Devuelve null si no existe.
        /// </summary>
        public Venta Buscar(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return null;

            Nodo actual = raiz;

            while (actual != null)
            {
                int comparacion = string.Compare(
                    codigo.Trim(),
                    actual.Valor.CodigoOperacion,
                    StringComparison.OrdinalIgnoreCase);

                if (comparacion == 0)
                {
                    return actual.Valor;
                }

                actual = comparacion < 0
                    ? actual.Izquierdo
                    : actual.Derecho;
            }

            return null;
        }
    }
}